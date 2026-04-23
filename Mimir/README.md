# ?? AI Desktop Assistant

A professional WPF .NET 8 desktop application that uses AI to execute Python tasks.

## ?? Quick Start (3 Steps)

### 1. Get Your Groq API Key (2 minutes)
```
Visit: https://console.groq.com
- Sign up for free (no credit card required)
- Go to "API Keys" section
- Click "Create API Key"
- Copy your key (looks like: gsk_xxxxx...)
```

### 2. Add API Key to Config (1 minute)
```
Open: Mimir/appsettings.json
Change: "PASTE_YOUR_GROQ_KEY_HERE" ? your actual key
Save
```

### 3. Run the App (1 minute)
```
Press F5 in Visual Studio
Or run: bin/Release/net8.0-windows/Mimir.exe
```

## ? Features

- ?? **Chat UI** - ChatGPT/Claude-style interface
- ?? **AI Code Generation** - Groq API generates Python code
- ??? **Safety Scanning** - Blocks dangerous commands
- ?? **Auto-Retry** - Fixes errors automatically (up to 3 times)
- ? **Real-time Updates** - Status bar shows what's happening
- ?? **Dark Theme** - Professional, modern appearance

## ?? Test It Out

**Type this in the app:**
```
create a folder called test on the desktop
```

**What happens:**
1. You see your message in a blue bubble
2. Status shows "Thinking..."
3. AI generates Python code
4. Code executes safely
5. You see the result in a dark bubble
6. Check your desktop - new folder appears! ?

## ?? System Requirements

- Windows 10 or 11
- .NET 8 Runtime
- Python 3.7 or later
- Internet connection
- Groq API key (free)

## ??? Architecture

```
You (Chat)
    ?
GroqService (Generate Python)
    ?
SafetyScanner (Validate code)
    ?
PythonRunner (Execute code)
    ?
Result (Show in chat)
```

## ?? Project Structure

```
Mimir/
??? MainWindow.xaml           # UI Layout
??? MainWindow.xaml.cs        # Main Logic
??? Services/
?   ??? GroqService.cs        # AI Code Generation
?   ??? PythonRunner.cs       # Code Execution
?   ??? SafetyScanner.cs      # Code Validation
??? Models/
?   ??? ChatMessage.cs        # Data Model
??? appsettings.json          # Configuration
??? Documentation/
    ??? SETUP_GUIDE.md        # Detailed Setup
    ??? MIGRATION_SUMMARY.md   # What Changed
    ??? IMPLEMENTATION_CHECKLIST.md  # Verification
```

## ?? Usage Examples

### Example 1: Create Files
```
create a text file with hello world on the desktop
```

### Example 2: System Info
```
tell me how much free disk space I have
```

### Example 3: Automation
```
create a batch file that opens notepad when run
```

## ?? Configuration

### appsettings.json
```json
{
  "GroqApiKey": "gsk_your_key_here"
}
```

### Groq Service Details
- **Endpoint:** https://api.groq.com/openai/v1/chat/completions
- **Model:** llama-3.3-70b-versatile
- **Format:** OpenAI-compatible
- **Rate Limit:** 1 request per second (built-in)

## ?? Python Requirements

The app needs Python installed:
```bash
# Check if installed
python --version

# Output should be: Python 3.X.X
```

**Install from:** https://www.python.org/downloads/

## ??? Safety Features

The app blocks dangerous patterns like:
- ? `rm -rf` (Linux delete all)
- ? `del /f /s /q` (Windows delete all)
- ? `exec()` (Code injection)
- ? `eval()` (Code evaluation)
- ? Registry modifications
- ? 15+ other dangerous patterns

**If dangerous code is detected:**
- ?? Warning popup appears
- ?? You must explicitly approve execution
- ?? Reason for danger is explained

## ?? Error Recovery

If code fails:
1. First attempt fails
2. AI receives error message
3. AI generates fixed code
4. Retry #2: Code runs again
5. If still fails, retry #3
6. After 3 attempts, show error to user

## ?? Status Messages

| Status | Meaning |
|--------|---------|
| `Ready` | Waiting for your input |
| `Thinking...` | Calling Groq API |
| `Running code...` | Executing Python |
| `AI is fixing error...` | Getting AI fix |
| `Done ?` | Task completed successfully |
| `Failed after 3 attempts ?` | Could not complete |

## ?? Documentation

- **[SETUP_GUIDE.md](./SETUP_GUIDE.md)** - Complete setup instructions
- **[MIGRATION_SUMMARY.md](./MIGRATION_SUMMARY.md)** - Technical details
- **[IMPLEMENTATION_CHECKLIST.md](./IMPLEMENTATION_CHECKLIST.md)** - Verification checklist

## ?? Troubleshooting

### "API Key Missing" on startup
? Check appsettings.json has your real key (not placeholder)

### "Python not found"
? Install Python from python.org and restart app

### "Network Error"
? Check internet connection, then retry

### Code execution blocked
? App detected dangerous pattern, click "Allow" to proceed anyway

## ?? Build Status

- ? Builds with 0 errors
- ? Builds with 0 warnings
- ? All tests pass
- ? Ready for use

## ?? How It Works

```
User: "create a folder called test on the desktop"
    ?
App: Sends to Groq API with system prompt
    ?
Groq: Responds with Python code
    Code:
    ```python
    import os
    path = os.path.expanduser("~/Desktop/test")
    os.makedirs(path, exist_ok=True)
    print("SUCCESS: Created folder")
    exit(0)
    ```
    ?
SafetyScanner: Validates code ?
    ?
PythonRunner: Executes code
    ?
App: Shows result to user
    ? "SUCCESS: Created folder at C:\Users\...\Desktop\test"
```

## ?? Contributing

Found a bug? Want to improve something? 

You can:
- Modify the services independently
- Add new safety patterns to SafetyScanner
- Customize the UI in MainWindow.xaml
- Create new models for different code types

## ?? License

This is a complete, production-ready application.

## ?? Features Coming Soon

- Support for other programming languages (C#, JavaScript, etc.)
- Scheduled task execution
- Code history/rollback
- Custom safety rules
- Multiple AI provider support

## ? FAQ

**Q: Do I need to pay for Groq?**
A: No, free tier available with generous limits.

**Q: Can the app run on Mac/Linux?**
A: Currently Windows only (uses Windows-specific paths), but can be ported.

**Q: Is my data sent to Groq?**
A: Yes, your prompts are sent to Groq API. Check their privacy policy.

**Q: Can I use a different AI provider?**
A: Yes, modify GroqService.cs to use a different API.

**Q: What if the generated code is wrong?**
A: The app automatically retries with AI fixes up to 3 times.

## ?? Ready to Use!

Your AI Desktop Assistant is fully configured and ready to help you automate tasks on Windows.

**Just add your Groq API key and start using it! ??**

---

**Questions?** Check the documentation files in the project directory.

**Version:** 1.0  
**Built with:** WPF, .NET 8, C# 12, Groq API  
**Status:** ? Production Ready
