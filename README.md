# Unik Indic Keyboard

A beautiful Windows keyboard application for typing in Marathi and Hindi using English to Devanagari transliteration. Works exactly like Google Indic Keyboard.

## Features

- **Real-time Transliteration**: Type "KITI" → "किती" instantly
- **Marathi & Hindi Support**: Toggle between languages easily
- **Elegant UI**: Modern, intuitive design matching Google's Material Design
- **System Tray**: Minimize to tray for quick access
- **Auto-commit**: Words auto-commit after 1.5 seconds of typing pause

## How It Works

The keyboard uses a phonetic transliteration engine that maps English letters to Devanagari characters:

1. **Phonetic Mapping**: Each English letter maps to Devanagari based on pronunciation
   - K → क, I → इ, T → त, I → ई = किती

2. **Akshara Processing**: Handles implicit vowels and consonant clusters
   - Consonants have implicit 'a' vowel (क = ka)
   - Matras modify the vowel (का = kaa)

3. **Conjunct Handling**: Manages consonant clusters (क्ष = ksh, ज्ञ = jny)

## Installation

### From Release
1. Download the latest `.exe` from [Releases](https://github.com/your-repo/releases)
2. Run the application
3. The keyboard window will appear

### Build from Source
```bash
git clone https://github.com/your-repo/unik-indic-keyboard.git
cd unik-indic-keyboard
dotnet build -c Release
dotnet run
```

## Usage

1. **Type in English**: Watch Devanagari appear in real-time
2. **Space**: Commits the current word and adds a space
3. **Enter**: Commits the word and adds a new line
4. **Backspace**: Deletes characters
5. **Language Toggle**: Click मराठी or हिंदी to switch languages
6. **Hide**: Minimize to system tray

## Keyboard Layout

```
Q W E R T Y U I O P
 A S D F G H J K L
Shift Z X C V B M Back
123 , [Space] . ? ! Enter
```

## Development

### Requirements
- .NET 8 SDK
- Windows 10/11

### Build
```bash
dotnet build -c Release
```

### Publish
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

### GitHub Actions
The project includes automatic CI/CD:
- Builds on every push to main
- Creates releases on version tags (v1.0.0)

## Technical Details

- **Framework**: .NET 8 WPF
- **Architecture**: MVVM-light
- **Keyboard Input**: Win32 API for clipboard and keystroke simulation
- **System Tray**: Hardcodet.NotifyIcon.Wpf

## License

MIT License

## Contributing

Pull requests are welcome! Please follow the existing code style and include tests for new features.