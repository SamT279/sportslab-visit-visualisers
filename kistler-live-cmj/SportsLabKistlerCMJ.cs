using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Xml;

namespace SportsLabKistlerCMJ
{
    public class BoardOption
    {
        public string name;
        public int value;
        public bool selected;
    }

    public class PlateOption
    {
        public string key;
        public string name;
        public string type;
        public string serial;
        public string defaultPit;
        public string source;
        public bool activeInBioWare;
    }

    public class PlateCalibration
    {
        public string Key;
        public string Name;
        public string Type;
        public string SerialNumber;
        public string Source; // "Configuration.xml" | "config.xml" | "Demo"
        public bool ActiveInBioWare;
        public string DefaultPit = "A";
        public int Channels = 8;
        public bool IsInternalAmp = true;
        public string WidthMm = "600";
        public string LengthMm = "900";
        public string AMm = "210";
        public string BMm = "350";
        public string AzxMm = "-52";
        // Range1..Range4 -> 8 sensitivities: [Sx12, Sx34, Sy14, Sy23, Sz1, Sz2, Sz3, Sz4]
        public Dictionary<string, string[]> RangeSensitivities = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        public string DefaultRangeXY = "Range4";
        public string DefaultRangeZ = "Range4";
        public string[] CopX = new[] { "0", "0", "0", "0", "0", "0" };
        public string[] CopY = new[] { "0", "0", "0", "0", "0", "0" };
        public string RawExternalAmpInnerXml = null;
    }

    public static class PlateLibrary
    {
        public static readonly Dictionary<string, int> PitStartChannel = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "A", 1 },
            { "B", 9 },
            { "C", 17 },
            { "D", 25 },
            { "E", 33 },
            { "F", 41 },
            { "G", 49 },
            { "H", 57 }
        };

        public static string StartChannelToPit(int startCh, bool isZeroBased)
        {
            int oneBased = isZeroBased ? (startCh + 1) : startCh;
            foreach (var kv in PitStartChannel)
                if (kv.Value == oneBased) return kv.Key;
            if (oneBased >= 1 && oneBased <= 64)
            {
                int idx = (oneBased - 1) / 8;
                string[] letters = { "A", "B", "C", "D", "E", "F", "G", "H" };
                if (idx >= 0 && idx < letters.Length) return letters[idx];
            }
            return "A";
        }

        public static List<PlateCalibration> Plates = new List<PlateCalibration>();

        public static void LoadFromDisk(string bioConfigPath, string dsConfigPath)
        {
            Plates.Clear();

            // 1. Parse C:\Kistler\BioWare\XML\Configuration.xml (all lab plates with full SR1..SR4 calibration!)
            if (!string.IsNullOrEmpty(bioConfigPath) && File.Exists(bioConfigPath))
            {
                try
                {
                    var doc = new XmlDocument();
                    doc.Load(bioConfigPath);
                    var devNodes = doc.SelectNodes("//Device");
                    if (devNodes != null)
                    {
                        int idx = 1;
                        foreach (XmlNode dev in devNodes)
                        {
                            var pc = ParseBioWareConfigurationDevice(dev, idx++);
                            if (pc != null) Plates.Add(pc);
                        }
                    }
                }
                catch { }
            }

            // 2. Parse C:\Kistler\BioWare\XML\config.xml (active DataServer XML — merge/update active pit & sensitivities)
            if (!string.IsNullOrEmpty(dsConfigPath) && File.Exists(dsConfigPath))
            {
                try
                {
                    var doc = new XmlDocument();
                    doc.Load(dsConfigPath);
                    var devNodes = doc.SelectNodes("//Device");
                    if (devNodes != null)
                    {
                        int idx = 1;
                        foreach (XmlNode dev in devNodes)
                        {
                            var dsPlate = ParseDataServerConfigDevice(dev, idx++);
                            if (dsPlate == null) continue;
                            var existing = Plates.FirstOrDefault(p =>
                                (!string.IsNullOrEmpty(dsPlate.SerialNumber) && p.SerialNumber == dsPlate.SerialNumber) ||
                                string.Equals(p.Name, dsPlate.Name, StringComparison.OrdinalIgnoreCase));
                            if (existing != null)
                            {
                                existing.ActiveInBioWare = true;
                                existing.DefaultPit = dsPlate.DefaultPit;
                                if (!existing.RangeSensitivities.ContainsKey(dsPlate.DefaultRangeZ) && dsPlate.RangeSensitivities.ContainsKey(dsPlate.DefaultRangeZ))
                                    existing.RangeSensitivities[dsPlate.DefaultRangeZ] = dsPlate.RangeSensitivities[dsPlate.DefaultRangeZ];
                            }
                            else
                            {
                                Plates.Add(dsPlate);
                            }
                        }
                    }
                }
                catch { }
            }

            // 3. Fallback demo plates if running on a PC without BioWare installed
            if (Plates.Count == 0)
            {
                Plates.Add(new PlateCalibration { Key = "FP1", Name = "FP1", Type = "9287CA", SerialNumber = "1749482", Source = "Demo", DefaultPit = "G", ActiveInBioWare = false });
                Plates.Add(new PlateCalibration { Key = "FP2", Name = "FP2", Type = "9287BA", SerialNumber = "Demo-FP2", Source = "Demo", DefaultPit = "C", ActiveInBioWare = false });
                Plates.Add(new PlateCalibration { Key = "FP3", Name = "FP3", Type = "9287BA", SerialNumber = "1006665", Source = "Demo", DefaultPit = "A", ActiveInBioWare = true });
            }
        }

        private static string ChildText(XmlNode parent, string tag, string defVal)
        {
            if (parent == null) return defVal;
            var n = parent.SelectSingleNode(tag);
            return (n != null && !string.IsNullOrWhiteSpace(n.InnerText)) ? n.InnerText.Trim() : defVal;
        }

        private static PlateCalibration ParseBioWareConfigurationDevice(XmlNode dev, int idx)
        {
            string name = ChildText(dev, "Name", "FP" + idx);
            string type = ChildText(dev, "Type", "9287BA");
            string sn = ChildText(dev, "SerialNumber", "");
            int ch = 8; int.TryParse(ChildText(dev, "Channels", "8"), out ch);
            int startCh = 0; int.TryParse(ChildText(dev, "StartChannel", "0"), out startCh);
            bool active = string.Equals(ChildText(dev, "Active", "false"), "true", StringComparison.OrdinalIgnoreCase);

            var pc = new PlateCalibration
            {
                Key = name + "_" + (string.IsNullOrEmpty(sn) ? idx.ToString() : sn),
                Name = name,
                Type = type,
                SerialNumber = sn,
                Source = "Configuration.xml",
                ActiveInBioWare = active,
                DefaultPit = StartChannelToPit(startCh, true),
                Channels = ch
            };

            var internalNode = dev.SelectSingleNode("PlateInternalAmp");
            var externalNode = dev.SelectSingleNode("PlateExternalAmp");
            if (internalNode != null)
            {
                pc.IsInternalAmp = true;
                var phys = internalNode.SelectSingleNode("Physical");
                pc.WidthMm = ChildText(phys, "Width_mm", "600");
                pc.LengthMm = ChildText(phys, "Length_mm", "900");
                pc.AMm = ChildText(phys, "a_mm", "210");
                pc.BMm = ChildText(phys, "b_mm", "350");
                pc.AzxMm = ChildText(phys, "Azx_mm", "-52");

                var sens = internalNode.SelectSingleNode("Sensitivities");
                if (sens != null)
                {
                    for (int r = 1; r <= 4; r++)
                    {
                        var nodes = sens.SelectNodes("SR" + r + "_mVperN");
                        if (nodes != null && nodes.Count >= 8)
                        {
                            string[] vals = new string[8];
                            for (int i = 0; i < 8; i++) vals[i] = nodes[i].InnerText.Trim();
                            pc.RangeSensitivities["Range" + r] = vals;
                        }
                    }
                }
                var cop = internalNode.SelectSingleNode("COP_polynomial");
                if (cop != null)
                {
                    var xs = cop.SelectNodes("X");
                    var ys = cop.SelectNodes("Y");
                    if (xs != null && xs.Count == 6) for (int i = 0; i < 6; i++) pc.CopX[i] = xs[i].InnerText.Trim();
                    if (ys != null && ys.Count == 6) for (int i = 0; i < 6; i++) pc.CopY[i] = ys[i].InnerText.Trim();
                }
                return pc;
            }
            if (externalNode != null)
            {
                pc.IsInternalAmp = false;
                pc.RawExternalAmpInnerXml = externalNode.InnerXml;
                return pc;
            }
            return null;
        }

        private static PlateCalibration ParseDataServerConfigDevice(XmlNode dev, int idx)
        {
            string name = ChildText(dev, "Name", "FP" + idx);
            string type = ChildText(dev, "Type", "9287BA");
            string sn = ChildText(dev, "SerialNumber", "");
            int ch = 8; int.TryParse(ChildText(dev, "Channels", "8"), out ch);
            int startCh = 1; int.TryParse(ChildText(dev, "StartChannel", "1"), out startCh);

            var pc = new PlateCalibration
            {
                Key = name + "_" + (string.IsNullOrEmpty(sn) ? idx.ToString() : sn),
                Name = name,
                Type = type,
                SerialNumber = sn,
                Source = "config.xml",
                ActiveInBioWare = true,
                DefaultPit = StartChannelToPit(startCh, false),
                Channels = ch
            };

            var internalNode = dev.SelectSingleNode("PlateInternalAmp");
            if (internalNode != null)
            {
                var phys = internalNode.SelectSingleNode("Physical");
                pc.WidthMm = ChildText(phys, "Width_mm", "600");
                pc.LengthMm = ChildText(phys, "Length_mm", "900");
                pc.AMm = ChildText(phys, "a_mm", "210");
                pc.BMm = ChildText(phys, "b_mm", "350");
                pc.AzxMm = ChildText(phys, "Azx_mm", "-52");

                var ctrl = internalNode.SelectSingleNode("Control");
                pc.DefaultRangeXY = ChildText(ctrl, "RangeXY", "Range4");
                pc.DefaultRangeZ = ChildText(ctrl, "RangeZ", "Range4");

                var sens = internalNode.SelectSingleNode("Sensitivities");
                if (sens != null)
                {
                    string[] vals = new[]
                    {
                        ChildText(sens, "Sx12_mVperN", "1.85"),
                        ChildText(sens, "Sx34_mVperN", "1.85"),
                        ChildText(sens, "Sy14_mVperN", "1.85"),
                        ChildText(sens, "Sy23_mVperN", "1.85"),
                        ChildText(sens, "Sz1_mVperN", "0.94"),
                        ChildText(sens, "Sz2_mVperN", "0.94"),
                        ChildText(sens, "Sz3_mVperN", "0.94"),
                        ChildText(sens, "Sz4_mVperN", "0.94")
                    };
                    pc.RangeSensitivities[pc.DefaultRangeZ] = vals;
                }
                return pc;
            }
            return null;
        }

        public static List<PlateOption> GetPlateOptions()
        {
            var list = new List<PlateOption>();
            foreach (var p in Plates)
            {
                list.Add(new PlateOption
                {
                    key = p.Key,
                    name = p.Name,
                    type = p.Type,
                    serial = p.SerialNumber,
                    defaultPit = p.DefaultPit,
                    source = p.Source,
                    activeInBioWare = p.ActiveInBioWare
                });
            }
            list.Add(new PlateOption
            {
                key = "__BIOWARE_CONFIG__",
                name = "BioWare config.xml (as-is)",
                type = "Use current BioWare active setup",
                serial = "",
                defaultPit = "A",
                source = "config.xml",
                activeInBioWare = false
            });
            return list;
        }

        public static string BuildTempDataServerXml(PlateCalibration plate, string pitLetter, string rangeName)
        {
            if (string.IsNullOrEmpty(pitLetter) || !PitStartChannel.ContainsKey(pitLetter)) pitLetter = plate.DefaultPit;
            int startCh = PitStartChannel.ContainsKey(pitLetter) ? PitStartChannel[pitLetter] : 1;
            if (string.IsNullOrEmpty(rangeName)) rangeName = "Range4";

            string[] sens = null;
            if (plate.RangeSensitivities.ContainsKey(rangeName)) sens = plate.RangeSensitivities[rangeName];
            else if (plate.RangeSensitivities.ContainsKey("Range4")) { sens = plate.RangeSensitivities["Range4"]; rangeName = "Range4"; }
            else if (plate.RangeSensitivities.Count > 0)
            {
                var first = plate.RangeSensitivities.First();
                sens = first.Value;
                rangeName = first.Key;
            }
            if (sens == null || sens.Length < 8)
                sens = new[] { "1.85", "1.85", "1.85", "1.85", "0.94", "0.94", "0.94", "0.94" };

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\" ?>");
            sb.AppendLine("<Devices xsi:noNamespaceSchemaLocation=\"C:\\Program Files (x86)\\Kistler\\DataServer\\DeviceConfiguration.xsd\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">");
            sb.AppendLine("    <ConfigurationName>SportsLab Live CMJ</ConfigurationName>");
            sb.AppendLine("    <Device>");
            sb.AppendLine("        <StartChannel>" + startCh + "</StartChannel>");
            sb.AppendLine("        <Channels>" + plate.Channels + "</Channels>");
            sb.AppendLine("        <Type>" + SecurityElementEscape(plate.Type) + "</Type>");
            sb.AppendLine("        <SerialNumber>" + SecurityElementEscape(plate.SerialNumber) + "</SerialNumber>");
            sb.AppendLine("        <Name>" + SecurityElementEscape(plate.Name) + "</Name>");
            if (plate.IsInternalAmp)
            {
                sb.AppendLine("        <PlateInternalAmp>");
                sb.AppendLine("            <Physical>");
                sb.AppendLine("                <Width_mm>" + plate.WidthMm + "</Width_mm>");
                sb.AppendLine("                <Length_mm>" + plate.LengthMm + "</Length_mm>");
                sb.AppendLine("                <a_mm>" + plate.AMm + "</a_mm>");
                sb.AppendLine("                <b_mm>" + plate.BMm + "</b_mm>");
                sb.AppendLine("                <Azx_mm>" + plate.AzxMm + "</Azx_mm>");
                sb.AppendLine("            </Physical>");
                sb.AppendLine("            <Sensitivities>");
                sb.AppendLine("                <Sx12_mVperN>" + sens[0] + "</Sx12_mVperN>");
                sb.AppendLine("                <Sx34_mVperN>" + sens[1] + "</Sx34_mVperN>");
                sb.AppendLine("                <Sy14_mVperN>" + sens[2] + "</Sy14_mVperN>");
                sb.AppendLine("                <Sy23_mVperN>" + sens[3] + "</Sy23_mVperN>");
                sb.AppendLine("                <Sz1_mVperN>" + sens[4] + "</Sz1_mVperN>");
                sb.AppendLine("                <Sz2_mVperN>" + sens[5] + "</Sz2_mVperN>");
                sb.AppendLine("                <Sz3_mVperN>" + sens[6] + "</Sz3_mVperN>");
                sb.AppendLine("                <Sz4_mVperN>" + sens[7] + "</Sz4_mVperN>");
                sb.AppendLine("            </Sensitivities>");
                sb.AppendLine("            <Control>");
                sb.AppendLine("                <RangeXY>" + rangeName + "</RangeXY>");
                sb.AppendLine("                <RangeZ>" + rangeName + "</RangeZ>");
                sb.AppendLine("            </Control>");
                sb.AppendLine("            <Offsets>");
                sb.AppendLine("                <AutoAdjustOffsets>true</AutoAdjustOffsets>");
                sb.AppendLine("            </Offsets>");
                sb.AppendLine("            <COP_polynomial>");
                for (int i = 0; i < 6; i++) sb.AppendLine("                <X>" + plate.CopX[i] + "</X>");
                for (int i = 0; i < 6; i++) sb.AppendLine("                <Y>" + plate.CopY[i] + "</Y>");
                sb.AppendLine("            </COP_polynomial>");
                sb.AppendLine("        </PlateInternalAmp>");
            }
            else if (!string.IsNullOrEmpty(plate.RawExternalAmpInnerXml))
            {
                sb.AppendLine("        <PlateExternalAmp>" + plate.RawExternalAmpInnerXml + "</PlateExternalAmp>");
            }
            sb.AppendLine("    </Device>");
            sb.AppendLine("</Devices>");

            string tempPath = Path.Combine(Path.GetTempPath(), "sportslab_kistler_active.xml");
            File.WriteAllText(tempPath, sb.ToString(), new UTF8Encoding(false));
            return tempPath;
        }

        private static string SecurityElementEscape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");
        }
    }

    public class CurvePoint
    {
        public double t;
        public double f;
    }

    public class JumpRecord
    {
        public int id;
        public string label;
        public double bwN;
        public double massKg;
        public double impulseHeightCm;
        public double flightHeightCm;
        public double takeoffVelMs;
        public double flightTimeMs;
        public double peakForceN;
        public double relPeakForceBw;
        public double meanPropForceN;
        public double peakPowerW;
        public double relPeakPowerWkg;
        public double meanPowerW;
        public double cmDepthCm;
        public double timeToTakeoffMs;
        public double rsiMod;
        public double peakLandingBw;
        public double tOnset;
        public double tMinForce;
        public double tBottom;
        public double tTakeoff;
        public double tLanding;
        public double tPeakForce;
        public List<CurvePoint> curve;
    }

    // Read-only TypeLib inspector to discover exact Kistler DataServer enum constants at runtime
    public static class DataServerEnums
    {
        [DllImport("oleaut32.dll", CharSet = CharSet.Unicode)]
        private static extern int LoadRegTypeLib(ref Guid rguid, ushort wVerMajor, ushort wVerMinor, int lcid, out ITypeLib pptlib);

        public static Dictionary<string, int> BoardTypes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public static Dictionary<string, int> TriggerTypes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public static Dictionary<string, int> RangeTypes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public static bool HasDataServerCom = false;

        public static void Discover()
        {
            BoardTypes.Clear();
            TriggerTypes.Clear();
            RangeTypes.Clear();

            try
            {
                Type t = Type.GetTypeFromProgID("DataServer.DataServer");
                HasDataServerCom = (t != null);
            }
            catch { HasDataServerCom = false; }

            try
            {
                Guid tlbGuid = new Guid("0F22982F-F8B2-4605-8F6D-2922770B9087");
                ITypeLib tlib;
                int hr = LoadRegTypeLib(ref tlbGuid, 1, 3, 0, out tlib);
                if (hr != 0 || tlib == null) hr = LoadRegTypeLib(ref tlbGuid, 1, 2, 0, out tlib);
                if (hr == 0 && tlib != null)
                {
                    try
                    {
                        int count = tlib.GetTypeInfoCount();
                        for (int i = 0; i < count; i++)
                        {
                            ITypeInfo ti;
                            tlib.GetTypeInfo(i, out ti);
                            if (ti == null) continue;
                            try
                            {
                                string name, doc, help; int ctx;
                                ti.GetDocumentation(-1, out name, out doc, out ctx, out help);
                                IntPtr pAttr;
                                ti.GetTypeAttr(out pAttr);
                                try
                                {
                                    var attr = (System.Runtime.InteropServices.ComTypes.TYPEATTR)Marshal.PtrToStructure(
                                        pAttr, typeof(System.Runtime.InteropServices.ComTypes.TYPEATTR));
                                    if (attr.typekind == System.Runtime.InteropServices.ComTypes.TYPEKIND.TKIND_ENUM)
                                    {
                                        Dictionary<string, int> target = null;
                                        if (name.IndexOf("Board", StringComparison.OrdinalIgnoreCase) >= 0) target = BoardTypes;
                                        else if (name.IndexOf("Trigger", StringComparison.OrdinalIgnoreCase) >= 0) target = TriggerTypes;
                                        else if (name.IndexOf("Range", StringComparison.OrdinalIgnoreCase) >= 0) target = RangeTypes;

                                        if (target != null)
                                        {
                                            for (int v = 0; v < attr.cVars; v++)
                                            {
                                                IntPtr pVar;
                                                ti.GetVarDesc(v, out pVar);
                                                try
                                                {
                                                    var vd = (System.Runtime.InteropServices.ComTypes.VARDESC)Marshal.PtrToStructure(
                                                        pVar, typeof(System.Runtime.InteropServices.ComTypes.VARDESC));
                                                    string[] names = new string[1];
                                                    int fetched;
                                                    ti.GetNames(vd.memid, names, 1, out fetched);
                                                    if (fetched > 0 && vd.desc.lpvarValue != IntPtr.Zero)
                                                    {
                                                        object val = Marshal.GetObjectForNativeVariant(vd.desc.lpvarValue);
                                                        target[names[0]] = Convert.ToInt32(val);
                                                    }
                                                }
                                                finally { ti.ReleaseVarDesc(pVar); }
                                            }
                                        }
                                    }
                                }
                                finally { ti.ReleaseTypeAttr(pAttr); }
                            }
                            finally { Marshal.ReleaseComObject(ti); }
                        }
                    }
                    finally { Marshal.ReleaseComObject(tlib); }
                }
            }
            catch { }

            if (BoardTypes.Count == 0)
            {
                BoardTypes["brdKistler5695A1"] = 0;
                BoardTypes["brdKistler5691A1"] = 1;
                BoardTypes["brdKistler5695B"] = 2;
                BoardTypes["brdKistlerEthernet"] = 3;
            }
            if (TriggerTypes.Count == 0) TriggerTypes["trigImmediate"] = 0;
            if (RangeTypes.Count == 0) RangeTypes["rngBIP10VOLTS"] = 1;
        }

        public static List<BoardOption> GetBoardOptions()
        {
            var list = new List<BoardOption>();
            list.Add(new BoardOption { name = "Auto-Detect USB DAQ (Recommended)", value = -1, selected = true });
            foreach (var kv in BoardTypes.OrderBy(k => k.Value))
            {
                list.Add(new BoardOption { name = kv.Key, value = kv.Value, selected = false });
            }
            return list;
        }

        public static int GetTrigImmediate()
        {
            foreach (var kv in TriggerTypes)
                if (kv.Key.IndexOf("Immediate", StringComparison.OrdinalIgnoreCase) >= 0) return kv.Value;
            return 0;
        }

        public static int GetRngBip10Volts()
        {
            foreach (var kv in RangeTypes)
                if (kv.Key.IndexOf("BIP10", StringComparison.OrdinalIgnoreCase) >= 0) return kv.Value;
            return 1;
        }
    }

    // 1000 Hz MARS-Style Live CMJ State Machine & Biomechanics Engine
    public class CmjEngine
    {
        private const double G = 9.81;
        private readonly object _lock = new object();
        private double _fs = 1000.0;

        private double[] _ring = new double[4000];
        private int _ringHead = 0;
        private int _ringCount = 0;

        public string Phase = "DISCONNECTED";
        public double CurrentFz = 0.0;
        public double CurrentBwN = 0.0;
        public double CurrentBwSd = 0.0;
        public double WeighProgress = 0.0;

        private readonly List<double> _weighBuf = new List<double>(1200);
        private readonly Queue<double> _preOnsetBuf = new Queue<double>(600);
        private readonly List<double> _jumpBuf = new List<double>(6000);
        private int _onsetTriggerCount = 0;
        private int _readyEmptyCount = 0;
        private int _inFlightCount = 0;
        private bool _sawFlight = false;
        private int _postLandCount = 0;
        private int _capturedClearCount = 0;

        public string SignMode = "auto";
        private double _autoSign = 1.0;
        private int _negLoadCount = 0;

        public readonly List<JumpRecord> Jumps = new List<JumpRecord>();
        private int _nextId = 1;

        public void SetSampleRate(double fs)
        {
            lock (_lock)
            {
                _fs = Math.Max(100.0, fs);
                _ring = new double[(int)(_fs * 4.0)];
                _ringHead = 0;
                _ringCount = 0;
            }
        }

        public void SetDisconnected()
        {
            lock (_lock)
            {
                Phase = "DISCONNECTED";
                ResetTrackingLocked();
            }
        }

        public void ResetToIdle()
        {
            lock (_lock)
            {
                Phase = "IDLE";
                _autoSign = 1.0;
                _negLoadCount = 0;
                ResetTrackingLocked();
            }
        }

        private void ResetTrackingLocked()
        {
            CurrentBwN = 0.0;
            CurrentBwSd = 0.0;
            WeighProgress = 0.0;
            _weighBuf.Clear();
            _preOnsetBuf.Clear();
            _jumpBuf.Clear();
            _onsetTriggerCount = 0;
            _readyEmptyCount = 0;
            _inFlightCount = 0;
            _sawFlight = false;
            _postLandCount = 0;
            _capturedClearCount = 0;
        }

        public void PushSamples(double[] rawSamples, int count)
        {
            lock (_lock)
            {
                if (Phase == "DISCONNECTED") Phase = "IDLE";
                int weighNeeded = (int)(_fs * 1.0);
                int preBufMax = (int)(_fs * 0.40);
                int postLandNeeded = (int)(_fs * 0.45);
                int maxJumpSamples = (int)(_fs * 5.0);

                for (int i = 0; i < count; i++)
                {
                    double raw = rawSamples[i];
                    double fz;
                    if (SignMode == "invert") fz = -raw;
                    else if (SignMode == "normal") fz = raw;
                    else
                    {
                        if (raw < -150.0)
                        {
                            _negLoadCount++;
                            if (_negLoadCount > (int)(_fs * 0.15)) _autoSign = -1.0;
                        }
                        else if (raw > 150.0)
                        {
                            _negLoadCount = 0;
                            _autoSign = 1.0;
                        }
                        fz = raw * _autoSign;
                    }

                    CurrentFz = fz;
                    _ring[_ringHead] = fz;
                    _ringHead = (_ringHead + 1) % _ring.Length;
                    if (_ringCount < _ring.Length) _ringCount++;

                    if (Phase == "IDLE")
                    {
                        if (fz >= 150.0)
                        {
                            Phase = "WEIGHING";
                            _weighBuf.Clear();
                            _weighBuf.Add(fz);
                            WeighProgress = 0.0;
                        }
                    }
                    else if (Phase == "WEIGHING")
                    {
                        if (fz < 120.0)
                        {
                            Phase = "IDLE";
                            ResetTrackingLocked();
                        }
                        else
                        {
                            _weighBuf.Add(fz);
                            if (_weighBuf.Count > weighNeeded) _weighBuf.RemoveAt(0);
                            WeighProgress = Math.Min(1.0, (double)_weighBuf.Count / weighNeeded);

                            if (_weighBuf.Count >= weighNeeded)
                            {
                                double mean = 0;
                                for (int k = 0; k < _weighBuf.Count; k++) mean += _weighBuf[k];
                                mean /= _weighBuf.Count;
                                double sumSq = 0;
                                for (int k = 0; k < _weighBuf.Count; k++)
                                {
                                    double d = _weighBuf[k] - mean;
                                    sumSq += d * d;
                                }
                                double sd = Math.Sqrt(sumSq / _weighBuf.Count);
                                double maxAllowedSd = Math.Max(12.0, mean * 0.022);
                                if (mean >= 180.0 && sd <= maxAllowedSd)
                                {
                                    CurrentBwN = mean;
                                    CurrentBwSd = Math.Max(1.0, sd);
                                    Phase = "READY";
                                    _preOnsetBuf.Clear();
                                    _onsetTriggerCount = 0;
                                    _readyEmptyCount = 0;
                                }
                                else
                                {
                                    WeighProgress = 0.85;
                                }
                            }
                        }
                    }
                    else if (Phase == "READY")
                    {
                        _preOnsetBuf.Enqueue(fz);
                        while (_preOnsetBuf.Count > preBufMax) _preOnsetBuf.Dequeue();

                        if (fz < 35.0)
                        {
                            _readyEmptyCount++;
                            if (_readyEmptyCount > (int)(_fs * 1.2))
                            {
                                Phase = "IDLE";
                                ResetTrackingLocked();
                                continue;
                            }
                        }
                        else
                        {
                            _readyEmptyCount = 0;
                        }

                        double onsetThresh = Math.Max(25.0, 5.0 * CurrentBwSd);
                        if (Math.Abs(fz - CurrentBwN) > onsetThresh)
                        {
                            _onsetTriggerCount++;
                            if (_onsetTriggerCount >= Math.Max(5, (int)(_fs * 0.012)))
                            {
                                Phase = "JUMPING";
                                _jumpBuf.Clear();
                                foreach (double v in _preOnsetBuf) _jumpBuf.Add(v);
                                _inFlightCount = 0;
                                _sawFlight = false;
                                _postLandCount = 0;
                            }
                        }
                        else
                        {
                            _onsetTriggerCount = 0;
                        }
                    }
                    else if (Phase == "JUMPING")
                    {
                        _jumpBuf.Add(fz);
                        double flightThresh = Math.Max(18.0, Math.Min(40.0, CurrentBwN * 0.03));

                        if (!_sawFlight)
                        {
                            if (fz <= flightThresh)
                            {
                                _inFlightCount++;
                                if (_inFlightCount >= (int)(_fs * 0.14)) _sawFlight = true;
                            }
                            else
                            {
                                _inFlightCount = 0;
                            }

                            if (_jumpBuf.Count > maxJumpSamples)
                            {
                                Phase = (fz < 40.0) ? "IDLE" : "WEIGHING";
                                ResetTrackingLocked();
                            }
                        }
                        else
                        {
                            if (fz > flightThresh)
                            {
                                _postLandCount++;
                                if (_postLandCount >= postLandNeeded)
                                {
                                    var rec = AnalyseJumpLocked(_jumpBuf, CurrentBwN, CurrentBwSd, _fs);
                                    if (rec != null)
                                    {
                                        Jumps.Add(rec);
                                        Phase = "CAPTURED";
                                        _capturedClearCount = 0;
                                    }
                                    else
                                    {
                                        Phase = "IDLE";
                                        ResetTrackingLocked();
                                    }
                                }
                            }
                            else
                            {
                                _inFlightCount++;
                                if (_inFlightCount > (int)(_fs * 1.25))
                                {
                                    Phase = "IDLE";
                                    ResetTrackingLocked();
                                }
                            }
                        }
                    }
                    else if (Phase == "CAPTURED")
                    {
                        if (fz < 35.0)
                        {
                            _capturedClearCount++;
                            if (_capturedClearCount >= (int)(_fs * 0.55))
                            {
                                Phase = "IDLE";
                                ResetTrackingLocked();
                            }
                        }
                        else
                        {
                            _capturedClearCount = 0;
                        }
                    }
                }
            }
        }

        private JumpRecord AnalyseJumpLocked(List<double> f, double bwN, double bwSd, double fs)
        {
            int n = f.Count;
            if (n < 100 || bwN < 150.0) return null;
            double dt = 1.0 / fs;
            double massKg = bwN / G;

            double flightThresh = Math.Max(18.0, Math.Min(40.0, bwN * 0.03));
            int bestStart = -1, bestEnd = -1, bestLen = 0, curStart = -1;
            for (int i = 0; i < n; i++)
            {
                if (f[i] <= flightThresh)
                {
                    if (curStart == -1) curStart = i;
                }
                else if (curStart != -1)
                {
                    int len = i - curStart;
                    if (len > bestLen && curStart > 20)
                    {
                        bestLen = len; bestStart = curStart; bestEnd = i;
                    }
                    curStart = -1;
                }
            }
            if (bestStart == -1 || bestLen < (int)(fs * 0.14) || bestLen > (int)(fs * 1.25)) return null;

            int takeoffIdx = bestStart;
            int landingIdx = bestEnd;
            double flightTimeS = (landingIdx - takeoffIdx) * dt;
            double flightHeightCm = ((G * flightTimeS * flightTimeS) / 8.0) * 100.0;

            int quietEnd = Math.Min(takeoffIdx / 4, (int)(fs * 0.25));
            if (quietEnd >= 30)
            {
                double qMean = 0;
                for (int i = 0; i < quietEnd; i++) qMean += f[i];
                qMean /= quietEnd;
                double qSq = 0;
                for (int i = 0; i < quietEnd; i++) { double d = f[i] - qMean; qSq += d * d; }
                double qSd = Math.Sqrt(qSq / quietEnd);
                if (Math.Abs(qMean - bwN) < bwN * 0.05 && qSd < bwN * 0.025)
                {
                    bwN = qMean;
                    massKg = bwN / G;
                    bwSd = Math.Max(1.0, qSd);
                }
            }

            double onsetThresh = Math.Max(20.0, 5.0 * bwSd);
            int onsetIdx = 0;
            for (int i = Math.Min(quietEnd, takeoffIdx - 10); i < takeoffIdx; i++)
            {
                if (Math.Abs(f[i] - bwN) > onsetThresh)
                {
                    onsetIdx = Math.Max(0, i - (int)(fs * 0.030));
                    break;
                }
            }
            if (takeoffIdx - onsetIdx < (int)(fs * 0.15)) return null;

            int m = takeoffIdx - onsetIdx + 1;
            double[] vel = new double[m];
            double[] disp = new double[m];
            double[] pow = new double[m];
            vel[0] = 0.0; disp[0] = 0.0; pow[0] = 0.0;

            int minForceRel = 0;
            double minForceVal = f[onsetIdx];
            int peakForceRel = 0;
            double peakForceVal = 0.0;
            int bottomRel = 0;
            double minDispVal = 0.0;

            for (int k = 1; k < m; k++)
            {
                int idx = onsetIdx + k;
                double a0 = (f[idx - 1] - bwN) / massKg;
                double a1 = (f[idx] - bwN) / massKg;
                vel[k] = vel[k - 1] + 0.5 * (a0 + a1) * dt;
                disp[k] = disp[k - 1] + 0.5 * (vel[k - 1] + vel[k]) * dt;
                pow[k] = f[idx] * vel[k];

                if (f[idx] < minForceVal && k < (int)(m * 0.75)) { minForceVal = f[idx]; minForceRel = k; }
                if (f[idx] > peakForceVal) { peakForceVal = f[idx]; peakForceRel = k; }
                if (disp[k] < minDispVal) { minDispVal = disp[k]; bottomRel = k; }
            }

            double vTakeoff = vel[m - 1];
            double impulseHeightCm = (vTakeoff > 0.3 && vTakeoff < 6.0)
                ? ((vTakeoff * vTakeoff) / (2.0 * G)) * 100.0
                : flightHeightCm;

            double peakPowerW = 0.0, sumPowerW = 0.0, sumPropForce = 0.0;
            int propCount = 0;
            for (int k = bottomRel; k < m; k++)
            {
                if (pow[k] > peakPowerW) peakPowerW = pow[k];
                if (pow[k] > 0) sumPowerW += pow[k];
                sumPropForce += f[onsetIdx + k];
                propCount++;
            }
            double meanPowerW = propCount > 0 ? sumPowerW / propCount : 0.0;
            double meanPropForceN = propCount > 0 ? sumPropForce / propCount : peakForceVal;

            double peakLandN = bwN;
            for (int i = landingIdx; i < n; i++)
                if (f[i] > peakLandN) peakLandN = f[i];

            double timeToTakeoffS = (takeoffIdx - onsetIdx) * dt;
            double cmDepthCm = Math.Abs(minDispVal) * 100.0;
            double rsiMod = timeToTakeoffS > 0.05 ? (impulseHeightCm / 100.0) / timeToTakeoffS : 0.0;

            int stride = Math.Max(1, n / 280);
            var curvePts = new List<CurvePoint>(300);
            for (int i = 0; i < n; i += stride)
                curvePts.Add(new CurvePoint { t = Math.Round(i * dt, 4), f = Math.Round(Math.Max(0, f[i]), 1) });
            if ((n - 1) % stride != 0)
                curvePts.Add(new CurvePoint { t = Math.Round((n - 1) * dt, 4), f = Math.Round(Math.Max(0, f[n - 1]), 1) });

            int id = _nextId++;
            return new JumpRecord
            {
                id = id,
                label = "Jumper #" + id,
                bwN = Math.Round(bwN, 1),
                massKg = Math.Round(massKg, 1),
                impulseHeightCm = Math.Round(impulseHeightCm, 2),
                flightHeightCm = Math.Round(flightHeightCm, 2),
                takeoffVelMs = Math.Round(Math.Max(0, vTakeoff), 3),
                flightTimeMs = Math.Round(flightTimeS * 1000.0, 1),
                peakForceN = Math.Round(peakForceVal, 1),
                relPeakForceBw = Math.Round(peakForceVal / bwN, 2),
                meanPropForceN = Math.Round(meanPropForceN, 1),
                peakPowerW = Math.Round(peakPowerW, 1),
                relPeakPowerWkg = Math.Round(peakPowerW / massKg, 2),
                meanPowerW = Math.Round(meanPowerW, 1),
                cmDepthCm = Math.Round(cmDepthCm, 1),
                timeToTakeoffMs = Math.Round(timeToTakeoffS * 1000.0, 0),
                rsiMod = Math.Round(rsiMod, 2),
                peakLandingBw = Math.Round(peakLandN / bwN, 2),
                tOnset = Math.Round(onsetIdx * dt, 4),
                tMinForce = Math.Round((onsetIdx + minForceRel) * dt, 4),
                tBottom = Math.Round((onsetIdx + bottomRel) * dt, 4),
                tTakeoff = Math.Round(takeoffIdx * dt, 4),
                tLanding = Math.Round(landingIdx * dt, 4),
                tPeakForce = Math.Round((onsetIdx + peakForceRel) * dt, 4),
                curve = curvePts
            };
        }

        public double[] GetOscilloscopePoints(int maxPoints)
        {
            lock (_lock)
            {
                if (_ringCount == 0) return new double[0];
                int step = Math.Max(1, _ringCount / maxPoints);
                var outList = new List<double>(maxPoints + 2);
                int start = (_ringHead - _ringCount + _ring.Length) % _ring.Length;
                for (int i = 0; i < _ringCount; i += step)
                    outList.Add(Math.Round(_ring[(start + i) % _ring.Length], 1));
                return outList.ToArray();
            }
        }

        public object GetSnapshot(object statusObj, List<BoardOption> boards, List<PlateOption> plates)
        {
            lock (_lock)
            {
                return new
                {
                    status = statusObj,
                    boards = boards,
                    plates = plates,
                    live = new
                    {
                        phase = Phase,
                        currentFz = Math.Round(CurrentFz, 1),
                        bwN = Math.Round(CurrentBwN, 1),
                        weighProgress = Math.Round(WeighProgress, 2)
                    },
                    osc = GetOscilloscopePoints(200),
                    jumps = Jumps.ToList()
                };
            }
        }

        public void UndoLast() { lock (_lock) { if (Jumps.Count > 0) Jumps.RemoveAt(Jumps.Count - 1); } }
        public void DeleteById(int id) { lock (_lock) { Jumps.RemoveAll(j => j.id == id); } }
        public void ClearAll() { lock (_lock) { Jumps.Clear(); _nextId = 1; } }
    }

    public class AcquisitionManager
    {
        private readonly CmjEngine _engine;
        private Thread _worker;
        private volatile bool _stopFlag = false;
        private volatile bool _zeroFlag = false;
        private volatile bool _simJumpFlag = false;

        public volatile bool Connected = false;
        public string Mode = "simulator";
        public string PlateName = "";
        public string ActivePlateKey = "";
        public string ActivePit = "A";
        public string ActiveRange = "Range4";
        public string Message = "Ready to connect.";
        public int SampleRate = 1000;
        public string MethodPref = "impulse";
        public string ProjectorUrl = "";

        public AcquisitionManager(CmjEngine engine) { _engine = engine; }

        public object GetStatus()
        {
            int startCh = PlateLibrary.PitStartChannel.ContainsKey(ActivePit) ? PlateLibrary.PitStartChannel[ActivePit] : 1;
            return new
            {
                connected = Connected,
                mode = Mode,
                plateName = PlateName,
                plateKey = ActivePlateKey,
                pit = ActivePit,
                channels = startCh + "-" + (startCh + 7),
                range = ActiveRange,
                sampleRate = SampleRate,
                message = Message,
                method = MethodPref,
                hasDataServer = DataServerEnums.HasDataServerCom,
                projectorUrl = ProjectorUrl
            };
        }

        public void Connect(string mode, int boardType, int boardNum, string signMode, string plateKey, string pitLetter, string rangeName, out string error)
        {
            error = null;
            Disconnect();
            _engine.SignMode = string.IsNullOrEmpty(signMode) ? "auto" : signMode;
            ActivePlateKey = plateKey ?? "";
            ActivePit = (!string.IsNullOrEmpty(pitLetter) && PlateLibrary.PitStartChannel.ContainsKey(pitLetter)) ? pitLetter.ToUpperInvariant() : "A";
            ActiveRange = string.IsNullOrEmpty(rangeName) ? "Range4" : rangeName;

            _stopFlag = false;
            _zeroFlag = false;
            _simJumpFlag = false;
            Mode = mode;

            if (mode == "simulator")
            {
                var p = PlateLibrary.Plates.FirstOrDefault(x => x.Key == ActivePlateKey) ?? PlateLibrary.Plates.FirstOrDefault();
                SampleRate = 1000;
                _engine.SetSampleRate(SampleRate);
                _engine.ResetToIdle();
                int ch = PlateLibrary.PitStartChannel[ActivePit];
                PlateName = (p != null ? p.Name : "Sim Plate") + " • Pit " + ActivePit + " (Ch " + ch + "-" + (ch + 7) + ")";
                Connected = true;
                Message = "1000 Hz Simulator active (" + PlateName + ") — click 'Simulate Live Jump' to test.";
                _worker = new Thread(RunSimulatorLoop) { IsBackground = true };
                _worker.Start();
                return;
            }

            if (!DataServerEnums.HasDataServerCom)
            {
                error = "Kistler DataServer COM (DataServer.DataServer) is not installed on this PC. Switch Source to Simulator to test here, or run on the Lab 1 Kistler PC.";
                Message = error;
                return;
            }

            var readyEvent = new ManualResetEventSlim(false);
            string initError = null;
            _worker = new Thread(() => RunKistlerComLoop(boardType, boardNum, ActivePlateKey, ActivePit, ActiveRange, readyEvent, err => initError = err));
            _worker.IsBackground = true;
            _worker.SetApartmentState(ApartmentState.STA);
            _worker.Start();

            readyEvent.Wait(12000);
            if (!string.IsNullOrEmpty(initError))
            {
                error = initError;
                Message = initError;
                Disconnect();
            }
        }

        public void Disconnect()
        {
            _stopFlag = true;
            if (_worker != null && _worker.IsAlive) _worker.Join(2500);
            _worker = null;
            Connected = false;
            PlateName = "";
            _engine.SetDisconnected();
            Message = "Disconnected (plate placed safely into Reset).";
        }

        public void RequestZero() { _zeroFlag = true; _engine.ResetToIdle(); }
        public void TriggerSimJump() { _simJumpFlag = true; }

        private void RunKistlerComLoop(int requestedBoardType, int boardNum, string plateKey, string pitLetter, string rangeName, ManualResetEventSlim readyEvent, Action<string> onError)
        {
            dynamic server = null;
            dynamic daq = null;
            try
            {
                string configPath;
                string selectedLabel;
                PlateCalibration chosenPlate = PlateLibrary.Plates.FirstOrDefault(p => p.Key == plateKey);

                if (plateKey == "__BIOWARE_CONFIG__" || chosenPlate == null)
                {
                    configPath = @"C:\Kistler\BioWare\XML\config.xml";
                    if (!File.Exists(configPath))
                    {
                        onError("Could not find C:\\Kistler\\BioWare\\XML\\config.xml.");
                        readyEvent.Set();
                        return;
                    }
                    selectedLabel = "BioWare config.xml";
                }
                else
                {
                    configPath = PlateLibrary.BuildTempDataServerXml(chosenPlate, pitLetter, rangeName);
                    int startCh = PlateLibrary.PitStartChannel[pitLetter];
                    selectedLabel = chosenPlate.Name + " (" + chosenPlate.Type + ") • Pit " + pitLetter + " (Ch " + startCh + "-" + (startCh + 7) + ")";
                }

                Type dsType = Type.GetTypeFromProgID("DataServer.DataServer");
                server = Activator.CreateInstance(dsType);

                var candidates = new List<KeyValuePair<string, int>>();
                if (requestedBoardType >= 0)
                {
                    string bName = DataServerEnums.BoardTypes.FirstOrDefault(k => k.Value == requestedBoardType).Key ?? ("Board " + requestedBoardType);
                    candidates.Add(new KeyValuePair<string, int>(bName, requestedBoardType));
                }
                else
                {
                    foreach (var kv in DataServerEnums.BoardTypes
                        .OrderByDescending(k => k.Key.IndexOf("5695", StringComparison.OrdinalIgnoreCase) >= 0)
                        .ThenByDescending(k => k.Key.IndexOf("5691", StringComparison.OrdinalIgnoreCase) >= 0)
                        .ThenByDescending(k => k.Key.IndexOf("USB", StringComparison.OrdinalIgnoreCase) >= 0)
                        .ThenBy(k => k.Value))
                    {
                        if (kv.Key.IndexOf("Ethernet", StringComparison.OrdinalIgnoreCase) < 0)
                            candidates.Add(kv);
                    }
                    foreach (var kv in DataServerEnums.BoardTypes)
                        if (!candidates.Any(c => c.Value == kv.Value)) candidates.Add(kv);
                }

                string usedBoardName = "";
                Exception lastEx = null;
                foreach (var cand in candidates)
                {
                    try
                    {
                        daq = server.CreateDaqObject(configPath, cand.Value, boardNum);
                        if (daq != null) { usedBoardName = cand.Key; break; }
                    }
                    catch (Exception ex) { lastEx = ex; daq = null; }
                }

                if (daq == null)
                {
                    onError("Could not connect to Kistler DAQ box (make sure BioWare is CLOSED and USB DAQ is powered on). Last error: " + (lastEx != null ? lastEx.Message : "None"));
                    readyEvent.Set();
                    return;
                }

                int trigImm = DataServerEnums.GetTrigImmediate();
                int rngBip10 = DataServerEnums.GetRngBip10Volts();

                daq.MeasureOn();
                Thread.Sleep(250);
                try { daq.ReadOffsets(rngBip10); } catch { }

                dynamic dc = daq.GetDeviceCollection();
                dynamic plate = null;
                string pName = selectedLabel;
                foreach (dynamic dev in dc)
                {
                    plate = dev;
                    if (plateKey == "__BIOWARE_CONFIG__")
                    {
                        try { pName = (string)dev.Name; } catch { }
                    }
                    break;
                }
                if (plate == null)
                {
                    onError("No force plate found in " + configPath);
                    readyEvent.Set();
                    return;
                }

                SampleRate = 1000;
                int blockScans = 60000;
                _engine.SetSampleRate(SampleRate);
                _engine.ResetToIdle();
                PlateName = pName;
                Connected = true;
                Message = "Streaming live from " + pName + " [" + rangeName + " • " + usedBoardName + "] (BioWare closed).";
                readyEvent.Set();

                double[] chunkBuf = new double[4096];

                while (!_stopFlag)
                {
                    daq.Start(SampleRate, blockScans, trigImm, rngBip10);
                    int prevScan = 0;

                    while (!_stopFlag && (bool)daq.Running)
                    {
                        if (_zeroFlag)
                        {
                            _zeroFlag = false;
                            try { daq.Stop(); } catch { }
                            try { daq.ReadOffsets(rngBip10); } catch { }
                            _engine.ResetToIdle();
                            Message = "Plate zeroed / offsets updated (" + DateTime.Now.ToString("HH:mm:ss") + ").";
                            break;
                        }

                        int thisScan = (int)daq.LastAvailableScan;
                        if (thisScan > prevScan)
                        {
                            int startIdx = prevScan;
                            int endIdx = thisScan - 1;
                            if (endIdx >= startIdx)
                            {
                                int len = ReadFzChunk(plate, startIdx, endIdx, ref chunkBuf);
                                if (len > 0) _engine.PushSamples(chunkBuf, len);
                            }
                            prevScan = thisScan;
                        }
                        Thread.Sleep(20);
                    }

                    try { daq.Stop(); } catch { }
                    if (_stopFlag) break;
                    Thread.Sleep(25);
                }
            }
            catch (Exception ex)
            {
                if (!readyEvent.IsSet)
                {
                    onError("Kistler DataServer error: " + ex.Message);
                    readyEvent.Set();
                }
                else
                {
                    Message = "Stream interrupted: " + ex.Message;
                }
            }
            finally
            {
                try { if (daq != null) daq.Stop(); } catch { }
                try { if (daq != null) daq.MeasureOff(); } catch { }
                try { if (daq != null) Marshal.ReleaseComObject(daq); } catch { }
                try { if (server != null) Marshal.ReleaseComObject(server); } catch { }
                Connected = false;
            }
        }

        private int ReadFzChunk(dynamic plate, int startIdx, int endIdx, ref double[] buf)
        {
            int count = endIdx - startIdx + 1;
            if (count <= 0) return 0;
            if (buf.Length < count) buf = new double[count + 1024];
            try
            {
                Array arr = (Array)plate.arrFz(startIdx, endIdx);
                if (arr != null && arr.Length > 0)
                {
                    int lb = arr.GetLowerBound(0);
                    int ub = arr.GetUpperBound(0);
                    int n = ub - lb + 1;
                    if (buf.Length < n) buf = new double[n + 256];
                    for (int i = 0; i < n; i++) buf[i] = Convert.ToDouble(arr.GetValue(lb + i));
                    return n;
                }
            }
            catch { }

            for (int i = 0; i < count; i++)
                buf[i] = Convert.ToDouble(plate.Fz(startIdx + i));
            return count;
        }

        private void RunSimulatorLoop()
        {
            var rng = new Random();
            double[] chunk = new double[20];
            double[] activeScript = null;
            int scriptPos = 0;

            while (!_stopFlag)
            {
                if (_zeroFlag)
                {
                    _zeroFlag = false;
                    activeScript = null;
                    scriptPos = 0;
                    _engine.ResetToIdle();
                    Message = "Simulator plate zeroed (" + DateTime.Now.ToString("HH:mm:ss") + ").";
                }

                if (_simJumpFlag && activeScript == null)
                {
                    _simJumpFlag = false;
                    double mass = 52.0 + rng.NextDouble() * 26.0;
                    double targetH = 0.28 + rng.NextDouble() * 0.24;
                    activeScript = BuildRealisticCmjSamples(mass, targetH, rng);
                    scriptPos = 0;
                }

                for (int i = 0; i < chunk.Length; i++)
                {
                    double noise = (rng.NextDouble() - 0.5) * 4.0;
                    if (activeScript != null)
                    {
                        chunk[i] = Math.Max(0.0, activeScript[scriptPos++] + noise);
                        if (scriptPos >= activeScript.Length) { activeScript = null; scriptPos = 0; }
                    }
                    else
                    {
                        chunk[i] = Math.Max(0.0, noise);
                    }
                }
                _engine.PushSamples(chunk, chunk.Length);
                Thread.Sleep(20);
            }
        }

        private double[] BuildRealisticCmjSamples(double massKg, double targetHeightM, Random rng)
        {
            double g = 9.81;
            double bw = massKg * g;
            double vTo = Math.Sqrt(2.0 * g * targetHeightM);
            double ft = (2.0 * vTo) / g;
            double ftActual = ft * (1.01 + rng.NextDouble() * 0.025);
            double peakF = bw * (2.25 + rng.NextDouble() * 0.45);

            double unweightDur = 0.28;
            double dipFrac = 0.54;
            double negJ = -(2.0 / Math.PI) * dipFrac * unweightDur * bw;
            double posJPerSec = (2.0 / Math.PI) * (0.72 * (peakF - bw) + 0.28 * peakF) - 0.28 * bw;
            double propDur = Math.Max(0.26, Math.Min(0.65, (massKg * vTo - negJ) / Math.Max(200.0, posJPerSec)));

            double tStepOn = 0.25;
            double tQuietEnd = tStepOn + 1.35;
            double tUnwEnd = tQuietEnd + unweightDur;
            double tTakeoff = tUnwEnd + propDur;
            double tLanding = tTakeoff + ftActual;
            double tStepOff = tLanding + 0.85;
            double tEnd = tStepOff + 0.70;

            int total = (int)(tEnd * 1000.0);
            double[] arr = new double[total];
            for (int i = 0; i < total; i++)
            {
                double t = i / 1000.0;
                double f = 0.0;
                if (t < tStepOn) f = (t / tStepOn) * bw;
                else if (t < tQuietEnd) f = bw + Math.Sin(t * 22.0) * 3.0;
                else if (t < tUnwEnd)
                {
                    double u = (t - tQuietEnd) / unweightDur;
                    f = bw - Math.Sin(u * Math.PI) * (bw * dipFrac);
                }
                else if (t < tTakeoff)
                {
                    double u = (t - tUnwEnd) / propDur;
                    if (u < 0.72) f = bw + Math.Sin((u / 0.72) * Math.PI * 0.5) * (peakF - bw);
                    else f = peakF * Math.Cos(((u - 0.72) / 0.28) * Math.PI * 0.5);
                }
                else if (t < tLanding) f = 0.0;
                else if (t < tStepOff)
                {
                    double u = t - tLanding;
                    double spike = Math.Exp(-u * 13.0) * (peakF * 1.35) * Math.Sin(Math.Min(1.0, u / 0.055) * Math.PI * 0.5);
                    double damp = Math.Exp(-u * 6.0) * Math.Sin(u * 20.0) * (bw * 0.22);
                    f = Math.Max(0.0, bw + spike + damp);
                }
                else f = 0.0;
                arr[i] = f;
            }
            return arr;
        }
    }

    public static class Program
    {
        private static AcquisitionManager _acq;
        private static CmjEngine _engine;
        private static string _dashboardHtml;
        private static volatile bool _running = true;
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };

        private static string LoadEmbeddedDashboard()
        {
            var asm = Assembly.GetExecutingAssembly();
            using (var stream = asm.GetManifestResourceStream("dashboard.html"))
            {
                if (stream != null)
                    using (var sr = new StreamReader(stream, Encoding.UTF8))
                        return sr.ReadToEnd();
            }
            string diskPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dashboard.html");
            if (File.Exists(diskPath)) return File.ReadAllText(diskPath, Encoding.UTF8);
            return "<html><body><h1>dashboard.html resource missing</h1></body></html>";
        }

        [STAThread]
        public static void Main(string[] args)
        {
            bool noBrowser = args.Any(a => a.Equals("--no-browser", StringComparison.OrdinalIgnoreCase));
            bool autoSim = args.Any(a => a.Equals("--sim", StringComparison.OrdinalIgnoreCase));
            int port = 8765;
            string customBioXml = @"C:\Kistler\BioWare\XML\Configuration.xml";
            string customDsXml = @"C:\Kistler\BioWare\XML\config.xml";

            foreach (var a in args)
            {
                if (a.StartsWith("--port=", StringComparison.OrdinalIgnoreCase)) int.TryParse(a.Substring(7), out port);
                if (a.StartsWith("--bioxml=", StringComparison.OrdinalIgnoreCase)) customBioXml = a.Substring(9);
                if (a.StartsWith("--dsxml=", StringComparison.OrdinalIgnoreCase)) customDsXml = a.Substring(8);
            }

            Console.Title = "SportsLab @ CCCU — Live Kistler CMJ Server";
            Console.WriteLine("================================================================");
            Console.WriteLine("  SportsLab @ CCCU — Live Kistler CMJ (VH.0.03 Multi-Pit Ready)");
            Console.WriteLine("  100% Offline • RAM-Only Zero PII • BioWare NOT Required");
            Console.WriteLine("================================================================");

            DataServerEnums.Discover();
            PlateLibrary.LoadFromDisk(customBioXml, customDsXml);

            Console.WriteLine("  Kistler DataServer COM: " + (DataServerEnums.HasDataServerCom ? "DETECTED" : "Not present (Simulator ready)"));
            Console.WriteLine("  Loaded Plates (" + PlateLibrary.Plates.Count + "): " + string.Join(", ", PlateLibrary.Plates.Select(p => p.Name + " [" + p.Type + "]").ToArray()));

            _dashboardHtml = LoadEmbeddedDashboard();
            _engine = new CmjEngine();
            _acq = new AcquisitionManager(_engine);

            var defPlate = PlateLibrary.Plates.FirstOrDefault(p => p.ActiveInBioWare) ?? PlateLibrary.Plates.FirstOrDefault();
            if (defPlate != null)
            {
                _acq.ActivePlateKey = defPlate.Key;
                _acq.ActivePit = defPlate.DefaultPit;
            }

            string baseUrl = string.Format("http://127.0.0.1:{0}/", port);
            _acq.ProjectorUrl = baseUrl + "?view=projector";

            var listener = new TcpListener(IPAddress.Loopback, port);
            try { listener.Start(); }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: Could not bind " + baseUrl + " (" + ex.Message + ")");
                return;
            }

            if (autoSim || !DataServerEnums.HasDataServerCom)
            {
                string err;
                _acq.Connect("simulator", -1, 0, "auto", _acq.ActivePlateKey, _acq.ActivePit, "Range4", out err);
            }

            Console.WriteLine("  Control Panel:   " + baseUrl);
            Console.WriteLine("  Projector View:  " + _acq.ProjectorUrl);
            Console.WriteLine("  Press Ctrl+C or close this window to stop (resets plate safely).");
            Console.WriteLine("");

            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
                _running = false;
                _acq.Disconnect();
                try { listener.Stop(); } catch { }
                Environment.Exit(0);
            };
            AppDomain.CurrentDomain.ProcessExit += (s, e) => { try { _acq.Disconnect(); } catch { } };

            if (!noBrowser)
            {
                try { Process.Start(new ProcessStartInfo(baseUrl) { UseShellExecute = true }); } catch { }
            }

            var boards = DataServerEnums.GetBoardOptions();
            var plates = PlateLibrary.GetPlateOptions();

            while (_running)
            {
                TcpClient client;
                try { client = listener.AcceptTcpClient(); }
                catch { break; }
                ThreadPool.QueueUserWorkItem(_ => HandleTcpClient(client, boards, plates));
            }
        }

        private static void HandleTcpClient(TcpClient client, List<BoardOption> boards, List<PlateOption> plates)
        {
            using (client)
            {
                try
                {
                    client.ReceiveTimeout = 3000;
                    client.SendTimeout = 3000;
                    using (var ns = client.GetStream())
                    {
                        byte[] hdrBuf = new byte[16384];
                        int totalRead = 0, headerEnd = -1;
                        while (totalRead < hdrBuf.Length)
                        {
                            int r = ns.Read(hdrBuf, totalRead, hdrBuf.Length - totalRead);
                            if (r <= 0) break;
                            totalRead += r;
                            headerEnd = FindHeaderEnd(hdrBuf, totalRead);
                            if (headerEnd >= 0) break;
                        }
                        if (headerEnd < 0) return;

                        string headerText = Encoding.ASCII.GetString(hdrBuf, 0, headerEnd);
                        string[] lines = headerText.Split(new[] { "\r\n" }, StringSplitOptions.None);
                        if (lines.Length == 0) return;
                        string[] reqLine = lines[0].Split(' ');
                        if (reqLine.Length < 2) return;
                        string method = reqLine[0].ToUpperInvariant();
                        string rawUrl = reqLine[1];
                        int qIdx = rawUrl.IndexOf('?');
                        string path = (qIdx >= 0 ? rawUrl.Substring(0, qIdx) : rawUrl).ToLowerInvariant();

                        int contentLen = 0;
                        for (int i = 1; i < lines.Length; i++)
                            if (lines[i].StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                                int.TryParse(lines[i].Substring(15).Trim(), out contentLen);

                        int bodyStart = headerEnd + 4;
                        string bodyText = "";
                        if (contentLen > 0 && contentLen < 1024 * 1024)
                        {
                            byte[] bodyBytes = new byte[contentLen];
                            int already = Math.Min(contentLen, totalRead - bodyStart);
                            if (already > 0) Buffer.BlockCopy(hdrBuf, bodyStart, bodyBytes, 0, already);
                            int got = already;
                            while (got < contentLen)
                            {
                                int r = ns.Read(bodyBytes, got, contentLen - got);
                                if (r <= 0) break;
                                got += r;
                            }
                            bodyText = Encoding.UTF8.GetString(bodyBytes, 0, got);
                        }

                        if (method == "GET" && (path == "/" || path == "/index.html"))
                        {
                            WriteHttp(ns, "200 OK", "text/html; charset=utf-8", Encoding.UTF8.GetBytes(_dashboardHtml));
                        }
                        else if (method == "GET" && path == "/api/state")
                        {
                            WriteHttpJson(ns, _engine.GetSnapshot(_acq.GetStatus(), boards, plates));
                        }
                        else if (method == "POST" && path == "/api/connect")
                        {
                            var body = ParseJsonBody(bodyText);
                            string mode = body.ContainsKey("mode") ? Convert.ToString(body["mode"]) : "kistler";
                            int boardType = body.ContainsKey("boardType") ? Convert.ToInt32(body["boardType"]) : -1;
                            int boardNum = body.ContainsKey("boardNum") ? Convert.ToInt32(body["boardNum"]) : 0;
                            string sign = body.ContainsKey("sign") ? Convert.ToString(body["sign"]) : "auto";
                            string plateKey = body.ContainsKey("plateKey") ? Convert.ToString(body["plateKey"]) : _acq.ActivePlateKey;
                            string pit = body.ContainsKey("pit") ? Convert.ToString(body["pit"]) : _acq.ActivePit;
                            string range = body.ContainsKey("range") ? Convert.ToString(body["range"]) : "Range4";
                            string err;
                            _acq.Connect(mode, boardType, boardNum, sign, plateKey, pit, range, out err);
                            WriteHttpJson(ns, new { ok = string.IsNullOrEmpty(err), error = err, status = _acq.GetStatus() });
                        }
                        else if (method == "POST" && path == "/api/preview-xml")
                        {
                            var body = ParseJsonBody(bodyText);
                            string plateKey = body.ContainsKey("plateKey") ? Convert.ToString(body["plateKey"]) : "";
                            string pit = body.ContainsKey("pit") ? Convert.ToString(body["pit"]) : "A";
                            string range = body.ContainsKey("range") ? Convert.ToString(body["range"]) : "Range4";
                            var p = PlateLibrary.Plates.FirstOrDefault(x => x.Key == plateKey);
                            if (p == null) WriteHttpJson(ns, new { ok = false, error = "Plate not found" });
                            else
                            {
                                string pathOut = PlateLibrary.BuildTempDataServerXml(p, pit, range);
                                WriteHttpJson(ns, new { ok = true, path = pathOut, xml = File.ReadAllText(pathOut, Encoding.UTF8) });
                            }
                        }
                        else if (method == "POST" && path == "/api/disconnect")
                        {
                            _acq.Disconnect();
                            WriteHttpJson(ns, new { ok = true });
                        }
                        else if (method == "POST" && path == "/api/zero")
                        {
                            _acq.RequestZero();
                            WriteHttpJson(ns, new { ok = true });
                        }
                        else if (method == "POST" && path == "/api/sim-jump")
                        {
                            _acq.TriggerSimJump();
                            WriteHttpJson(ns, new { ok = true });
                        }
                        else if (method == "POST" && path == "/api/undo")
                        {
                            _engine.UndoLast();
                            WriteHttpJson(ns, new { ok = true });
                        }
                        else if (method == "POST" && path == "/api/delete")
                        {
                            var body = ParseJsonBody(bodyText);
                            int id = body.ContainsKey("id") ? Convert.ToInt32(body["id"]) : -1;
                            _engine.DeleteById(id);
                            WriteHttpJson(ns, new { ok = true });
                        }
                        else if (method == "POST" && path == "/api/clear")
                        {
                            _engine.ClearAll();
                            WriteHttpJson(ns, new { ok = true });
                        }
                        else if (method == "POST" && path == "/api/prefs")
                        {
                            var body = ParseJsonBody(bodyText);
                            if (body.ContainsKey("method")) _acq.MethodPref = Convert.ToString(body["method"]);
                            WriteHttpJson(ns, new { ok = true });
                        }
                        else
                        {
                            WriteHttp(ns, "404 Not Found", "text/plain", Encoding.ASCII.GetBytes("Not Found"));
                        }
                    }
                }
                catch { }
            }
        }

        private static int FindHeaderEnd(byte[] buf, int len)
        {
            for (int i = 0; i <= len - 4; i++)
                if (buf[i] == 13 && buf[i + 1] == 10 && buf[i + 2] == 13 && buf[i + 3] == 10) return i;
            return -1;
        }

        private static Dictionary<string, object> ParseJsonBody(string raw)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(raw)) return new Dictionary<string, object>();
                return Json.Deserialize<Dictionary<string, object>>(raw) ?? new Dictionary<string, object>();
            }
            catch { return new Dictionary<string, object>(); }
        }

        private static void WriteHttpJson(NetworkStream ns, object obj)
        {
            WriteHttp(ns, "200 OK", "application/json; charset=utf-8", Encoding.UTF8.GetBytes(Json.Serialize(obj)));
        }

        private static void WriteHttp(NetworkStream ns, string status, string contentType, byte[] body)
        {
            string hdr = "HTTP/1.1 " + status + "\r\n"
                + "Content-Type: " + contentType + "\r\n"
                + "Content-Length: " + body.Length + "\r\n"
                + "Cache-Control: no-store\r\n"
                + "Connection: close\r\n\r\n";
            byte[] hb = Encoding.ASCII.GetBytes(hdr);
            ns.Write(hb, 0, hb.Length);
            if (body.Length > 0) ns.Write(body, 0, body.Length);
            ns.Flush();
        }
    }
}
