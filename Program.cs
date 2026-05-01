//MIT License

//Copyright (c) 2026 Henrik Åsman

//Permission is hereby granted, free of charge, to any person obtaining a copy
//of this software and associated documentation files (the "Software"), to deal
//in the Software without restriction, including without limitation the rights
//to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//copies of the Software, and to permit persons to whom the Software is
//furnished to do so, subject to the following conditions:

//The above copyright notice and this permission notice shall be included in all
//copies or substantial portions of the Software.

//THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
//SOFTWARE.

//#define _IN_DEVELOPMENT   // Undefine this before release

using System.Globalization;
using System.Reflection;
using System.Text;

namespace ZConvert
{
    internal class Program
    {
        private static DateTime buildDateTimeLocal;
        private static string? buildTimestamp;

        static void Main(string[] args)
        {
            string fileOut = "";
            string fileIn = "";
            bool xmlToDbg = false;
            bool blorbToZ = false;
            int operations = 0;

            if (args.Length == 0) args = new string[] { "--help" };

            // Get date of build in format "1st January 2025"
            buildDateTimeLocal = GetBuildDateUtc(Assembly.GetExecutingAssembly()).ToLocalTime();
            buildTimestamp = buildDateTimeLocal.ToString("dxx xMM yyyy");
            buildTimestamp = buildTimestamp.Replace("x01", "January");
            buildTimestamp = buildTimestamp.Replace("x02", "February");
            buildTimestamp = buildTimestamp.Replace("x03", "March");
            buildTimestamp = buildTimestamp.Replace("x04", "April");
            buildTimestamp = buildTimestamp.Replace("x05", "May");
            buildTimestamp = buildTimestamp.Replace("x06", "June");
            buildTimestamp = buildTimestamp.Replace("x07", "July");
            buildTimestamp = buildTimestamp.Replace("x08", "August");
            buildTimestamp = buildTimestamp.Replace("x09", "September");
            buildTimestamp = buildTimestamp.Replace("x10", "October");
            buildTimestamp = buildTimestamp.Replace("x11", "November");
            buildTimestamp = buildTimestamp.Replace("x12", "December");
            buildTimestamp = buildTimestamp[..2] switch
            {
                "1x" or "21" or "31" => buildTimestamp.Replace("xx", "st"),
                "2x" or "22" => buildTimestamp.Replace("xx", "nd"),
                "3x" or "23" => buildTimestamp.Replace("xx", "rd"),
                _ => buildTimestamp.Replace("xx", "th"),
            };
#if (_IN_DEVELOPMENT == True)
            buildTimestamp += ", in development";
#endif

            // Parse arguments
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "-bz":
                    case "--blorb_to_z":
                        blorbToZ = true;
                        operations++;
                        break;
                    case "-o":
                        if (args.Length > i + 1) fileOut = args[++i];
                        break;
                    case "-xd":
                    case "--xml_to_dbg":
                        xmlToDbg = true;
                        operations++;
                        break;
                    case "-h":
                    case "--help":
                    case "/?":
                        Console.WriteLine("ZConvert 0.1 ({0}) by Henrik Åsman, (c) 2026", buildTimestamp);
                        Console.WriteLine("Usage: zconvert [switches] [filename]");
                        Console.WriteLine("A collection of conversion scripts for the z-machine.");
                        Console.WriteLine();
                        Console.WriteLine(" -bz, blorb_to_z    Extract ZCOD-chunk from zblorb-file.");
                        Console.WriteLine(" -h, --help, /?     Show this help.");
                        Console.WriteLine(" -o                 Specify output filename (default is <filename>.out).");
                        Console.WriteLine(" -xd, --xml_to_dbg  Converts a XML debug file to the binary DBG format.");
                        Console.WriteLine("                      Description of XML debug-format: https://gist.github.com/EmacsUser/3960569");
                        Console.WriteLine("                      Description of DBG debug-format: https://inform-fiction.org/source/tm/chapter12.txt");
                        Console.WriteLine(" filename           Name of file to convert (source).");
                        Console.WriteLine();
                        Console.WriteLine("Report bugs/suggestions to: heasm66@gmail.com");
                        Console.WriteLine("ZConvert homepage: https://github.com/heasm66/zconvert");
                        return;
                    default:
                        fileIn = args[i];
                        if (fileOut == "") fileOut = String.Concat(fileIn, ".out");
                        break;
                }
            }

            Console.WriteLine("ZConvert 0.1 ({0}) by Henrik Åsman, (c) 2026", buildTimestamp);
            Console.WriteLine("A collection of conversion scripts for the z-machine.");
            Console.WriteLine();
            Console.WriteLine("File in : {0}", fileIn);
            Console.WriteLine("File out: {0}", fileOut);
            Console.WriteLine();

            if (operations == 1)
            {
                try
                {
                    if (xmlToDbg) DebugWriter.XmlToDbg(fileIn, fileOut);
                    if (blorbToZ) ExtractZCOD(fileIn, fileOut);
                    Console.WriteLine("Conversion successful!");
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error: {0} \r\n", e.Message);
                    Console.WriteLine("Conversion failed!");
                }
            }
            else
            {
                if (operations == 0)
                    Console.WriteLine("No operation!");
                else
                    Console.WriteLine("Can't do multiple operations!");
            }
        }

        private static DateTime GetBuildDateUtc(Assembly assembly)
        {
            const string BuildVersionMetadataPrefix = "+build";

            var attribute = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
            if (attribute?.InformationalVersion != null)
            {
                var value = attribute.InformationalVersion;
                var index = value.IndexOf(BuildVersionMetadataPrefix);
                if (index > 0)
                {
                    value = value[(index + BuildVersionMetadataPrefix.Length)..];
                    if (DateTime.TryParseExact(value, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
                    {
                        return result;
                    }
                }
            }

            return default;
        }

    private static void ExtractZCOD(string filenameBlorb, string filenameZCOD)
        {
            bool success = false;

            Stream streamIn = System.IO.File.OpenRead(filenameBlorb);
            string tempFile = System.IO.Path.GetTempFileName();
            Stream streamOut = System.IO.File.OpenWrite(tempFile);

            // test if the stream a blorb file with a ZCOD chunk first
            byte[] header = new byte[12];
            streamIn.Seek(0, SeekOrigin.Begin);
            if (streamIn.Length > 12) streamIn.ReadExactly(header, 0, 12);
            if (Encoding.ASCII.GetString(header[0..4]) == "FORM" && Encoding.ASCII.GetString(header[8..12]) == "IFRS")
            {
                // Found valid header for blorb file, test size and skip to start of z-machine file
                int chunkSize = (header[4] << 24) + (header[5] << 16) + (header[6] << 8) + header[7];
                if (streamIn.Length >= chunkSize + 8)
                {
                    streamIn.ReadExactly(header, 0, 12);  // read next 12 bytes
                    if (Encoding.ASCII.GetString(header[0..4]) == "RIdx")
                    {
                        // found resource index
                        int idxSize = (header[4] << 24) + (header[5] << 16) + (header[6] << 8) + header[7];
                        int resCnt = (header[8] << 24) + (header[9] << 16) + (header[10] << 8) + header[11];
                        for (int i = 0; i < resCnt; i++)
                        {
                            streamIn.Seek(24 + i * 12, SeekOrigin.Begin);
                            streamIn.ReadExactly(header, 0, 12);              // read one index post
                            string role = Encoding.ASCII.GetString(header[0..4]);
                            // header[4..8] is the resources id
                            int offset = (header[8] << 24) + (header[9] << 16) + (header[10] << 8) + header[11];
                            // read first bytes of resource
                            streamIn.Seek(offset, SeekOrigin.Begin);
                            streamIn.ReadExactly(header, 0, 12);
                            string type = Encoding.ASCII.GetString(header[0..4]);
                            int size = (header[4] << 24) + (header[5] << 16) + (header[6] << 8) + header[7];
                            int zVersion = header[8];
                            if (role == "Exec" && type == "ZCOD" && zVersion > 0 && zVersion < 9)
                            {
                                // found a z-code chunk
                                byte[] buffer = new byte[size];
                                streamIn.Seek(offset + 8, SeekOrigin.Begin);
                                streamIn.ReadExactly(buffer, 0, size);
                                streamOut.Write(buffer);
                                success = true;
                                break;
                            }
                        }
                    }
                }
            }

            // Finish up
            streamIn.Close();
            streamOut.Close();

            if (!success) throw new InvalidDataException("Unknown zblorb-file version.");

            File.Delete(filenameZCOD);
            File.Move(tempFile, filenameZCOD);
            
        }
    }
}
