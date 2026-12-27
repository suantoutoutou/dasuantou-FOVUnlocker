from pathlib import Path
from hashlib import sha256
from zipfile import ZipFile, ZipInfo, ZIP_DEFLATED

base = Path(__file__).resolve().parent
dist = base / 'dist'
dist.mkdir(exist_ok=True)
name = 'dasuantou-FOVUnlocker-1.0.1'
dll = 'Dasuantou.FOVUnlocker.dll'
plugin = 'BepInEx/plugins/Dasuantou.FOVUnlocker/'
binary = (base / 'bin/Release/net10.0' / dll).read_bytes()
assert b'com.dasuantou.fovunlocker' in binary and b'dasuantou-FOVUnlocker' in binary and b'1.0.1' in binary
docs = {n: (base/n).read_bytes() for n in ['LICENSE.md','README.md','README_CN.md','THIRD_PARTY_NOTICES.md']}
sources = {n: (base/n).read_bytes() for n in ['.gitignore','Build.bat','Dasuantou.FOVUnlocker.csproj','NuGet.Config','Plugin.cs','package.py']}
player = {plugin + dll: binary, **{plugin + n: v for n,v in docs.items()}}
checks = []
for suffix,files in [('', player), ('-Source', {**sources, **docs})]:
    path = dist / (name + suffix + '.zip')
    with ZipFile(path, 'w') as z:
        for n,b in sorted(files.items()):
            info = ZipInfo(n, date_time=(2026,12,27,0,0,0))
            info.create_system = 0
            info.external_attr = 32
            z.writestr(info, b, compress_type=ZIP_DEFLATED, compresslevel=9)
    with ZipFile(path) as z:
        assert z.testzip() is None and {n:z.read(n) for n in z.namelist()} == files
    checks.append(sha256(path.read_bytes()).hexdigest()+'  '+path.name)
checks.append(sha256(binary).hexdigest()+'  '+plugin+dll)
(dist/'SHA256.txt').write_text('\n'.join(checks)+'\n',encoding='utf-8',newline='\n')
print('\n'.join(checks))
