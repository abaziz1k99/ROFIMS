# LibreOffice Setup Guide

## Download
- **Link:** [https://www.libreoffice.org/download/download-libreoffice/](https://www.libreoffice.org/download/download-libreoffice/)
- Version: **LibreOffice Fresh** (Latest Stable)
- Platform: **Windows x86_64**

## Install
1. Download the `.msi` installer
2. Run the installer with default settings
3. Default install path: `C:\Program Files\LibreOffice\program\soffice.exe`

## Verify
Open terminal and run:
```bash
"C:\Program Files\LibreOffice\program\soffice.exe" --version
```

## Configuration
`appsettings.json` already configured:
```json
"LibreOffice": {
    "Path": "C:\\Program Files\\LibreOffice\\program\\soffice.exe"
}
```

> **Note:** If installed in a custom path, update `appsettings.json` accordingly.
