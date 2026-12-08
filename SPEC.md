# Indic Keyboard for Windows - Specification

## Project Overview
- **Project Name**: Unik Indic Keyboard
- **Type**: Windows Desktop Application (WPF/.NET 8)
- **Core Functionality**: English to Devanagari (Marathi/Hindi) transliteration keyboard with elegant UI
- **Target Users**: Marathi/Hindi users on Windows 10/11 who want Google Indic Keyboard experience

## UI/UX Specification

### Layout Structure
- **Main Window**: Compact floating keyboard (can be docked or floating)
- **System Tray**: Minimize to tray for quick access
- **Settings Panel**: Inline settings for language toggle, theme selection

### Visual Design
- **Color Palette**:
  - Primary: #1E88E5 (Blue)
  - Secondary: #424242 (Dark Gray)
  - Accent: #FF9800 (Orange)
  - Background: #FAFAFA (Light) / #212121 (Dark)
  - Key Normal: #FFFFFF (Light) / #424242 (Dark)
  - Key Pressed: #BBDEFB (Light Blue)
- **Typography**: 
  - Keys: Segoe UI, 16px
  - Devanagari Output: Mangal, 18px (fallback: Arial Unicode MS)
- **Spacing**: 4px between keys, 8px padding
- **Visual Effects**: Subtle key press animation (scale 0.95), rounded corners (6px)

### Components
1. **Keyboard Grid**: QWERTY layout with Devanagari transliteration preview
2. **Language Toggle**: Marathi (मराठी) / Hindi (हिंदी) switch
3. **Theme Toggle**: Light/Dark mode
4. **Backspace, Space, Enter, Shift** keys
5. **Candidate Panel**: Shows transliteration suggestions

## Functionality Specification

### Core Features
1. **Real-time Transliteration**: Type "KITI" → shows "किती" preview
2. **Multiple Languages**: Marathi and Hindi support
3. **Dictionary-based Suggestions**: Show word suggestions from built-in dictionary
4. **Hotkeys**: Ctrl+Space to toggle keyboard on/off
5. **System Tray**: Minimize to tray with context menu

### Transliteration Engine
- Full Marathi/Hindi phonetic mapping
- Handle vowel matras ( VMware, half-forms)
- Handle conjuncts (JY, KY, etc.)
- Handle punctuation and numbers

### User Interactions
- Click key → insert character + show preview
- Space → commit word, insert space
- Backspace → delete character
- Enter → commit word, new line
- Escape → clear current buffer

## Technical Architecture
- **Framework**: .NET 8 WPF
- **Build**: MSBuild
- **CI/CD**: GitHub Actions (windows-latest runner)

## Acceptance Criteria
1. Typing "KITI" produces "किती" in real-time
2. Keyboard launches on Windows 10/11 without errors
3. GitHub Actions workflow compiles and produces .exe
4. UI is responsive and matches specified design
5. System tray functionality works