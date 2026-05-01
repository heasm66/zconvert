## ZConvert

### Build native binaries

- **MacOS arm64**: `dotnet publish -c Release -r osx-arm64 --self-contained true -p:PublishAot=true`
- **MacOS intel**: `dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishAot=true`
- **Windows x64**: `dotnet publish -c Release -r win-x64 --self-contained true -p:PublishAot=true`
- **Windows x86**: `dotnet publish -c Release -r win-x86 --self-contained true -p:PublishAot=true`
- **Linux x64**: `dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishAot=true`
- **Linux arm64**: `dotnet publish -c Release -r linux-arm64 --self-contained true -p:PublishAot=true`

Precompiled binariers at: https://drive.google.com/drive/folders/1S3bItNfNJArQRzlK9zVPT_eZWqH7Q9vl
```
ZConvert 0.1 (1st May 2026) by Henrik Åsman, (c) 2026
Usage: zconvert [switches] [filename]
A collection of conversion scripts for the z-machine.

 -bz, blorb_to_z    Extract ZCOD-chunk from zblorb-file.
 -h, --help, /?     Show this help.
 -o                 Specify output filename (default is <filename>.out).
 -xd, --xml_to_dbg  Converts a XML debug file to the binary DBG format.
                      Description of XML debug-format: https://gist.github.com/EmacsUser/3960569
                      Description of DBG debug-format: https://inform-fiction.org/source/tm/chapter12.txt
 filename           Name of file to convert (source).

Report bugs/suggestions to: heasm66@gmail.com
ZConvert homepage: https://github.com/heasm66/zconvert

