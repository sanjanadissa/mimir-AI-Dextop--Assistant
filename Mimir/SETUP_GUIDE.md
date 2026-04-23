# AI Desktop Assistant - Groq API Setup Guide

## Project Overview

You now have a complete WPF .NET 8 desktop application called "AI Desktop Assistant" that uses the **Groq API** instead of Gemini.

### Key Features:
- ? Chat-style UI similar to ChatGPT/Claude
- ? Generates Python code using Groq API (llama-3.3-70b-versatile model)
- ? Safety scanning for dangerous commands
- ? Automatic retry with AI error fixing (up to 3 attempts)
- ? Real-time status updates
- ? Dark theme professional UI

---

## Project Structure

```
Mimir/
??? MainWindow.xaml                 # UI Layout
??? MainWindow.xaml.cs              # Main Logic & Event Handlers
??? App.xaml                        # App Configuration
??? appsettings.json                # API Key Configuration
??? Mimir.csproj                    # Project File
??? Models/
?   ??? ChatMessage.cs              # Chat Message Model
??? Services/
?   ??? GroqService.cs              # Groq API Integration (NEW!)
?   ??? PythonRunner.cs             # Python Execution
?   ??? SafetyScanner.cs            # Code Safety Validation
```

---

## Setup Instructions

### Step 1: Get Your Groq API Key

1. Go to [Groq Console](https://console.groq.com)
2. Sign up or log in with your account
3. Navigate to "API Keys" section
4. Create a new API key
5. Copy the key (it will look like: `gsk_xxxxxxxxxxxxx`)

### Step 2: Configure API Key

1. Open `appsettings.json` in your project
2. Replace `PASTE_YOUR_GROQ_KEY_HERE` with your actual Groq API key:

```json
{
  "GroqApiKey": "gsk_your_actual_key_here"
}
```

3. Save the file

### Step 3: Ensure Python is Installed

The app requires Python to be installed and available in your system PATH.

```bash
# Verify Python is installed
python --version

# Should output something like:
# Python 3.11.0
```

If Python is not installed, download it from [python.org](https://www.python.org/downloads/)

---

## Running the Application

1. Build the project (it's already configured to build successfully)
2. Run the application
3. The app will:
   - Load your API key from `appsettings.json`
   - Validate that you have a valid key
   - Show "Ready" status when everything is configured

### First Test: Create a Folder on Desktop

Try this task to verify everything works end-to-end:

**Type in the input box:**
```
create a folder called test on the desktop
```

**What happens:**
1. ? App shows your message in blue bubble (right side)
2. ? Status shows "Thinking..."
3. ? Groq API generates Python code
4. ? Code is scanned for dangerous patterns
5. ? Code runs via Python
6. ? Result is shown in dark bubble (left side)
7. ? Status shows "Done ?"

If the code fails, the app automatically:
- Sends error to Groq API
- Asks AI to fix it
- Retries up to 3 times total

---

## API Configuration Details

### Groq Service Setup

The `GroqService.cs` uses:

- **Endpoint:** `https://api.groq.com/openai/v1/chat/completions`
- **Model:** `llama-3.3-70b-versatile` (Fast, free tier available)
- **Format:** OpenAI-compatible API format
- **Auth:** Bearer token in Authorization header
- **Rate Limiting:** 1 second minimum between requests (built-in protection)

### System Prompt

The AI is instructed to:
- Generate only Python code (no explanations)
- Use Python's built-in methods for paths
- Never hardcode file paths or usernames
- Wrap code in try/except
- Print `SUCCESS:` or `FAILED:` messages
- Use `exit(1)` on failure

---

## Features Explained

### 1. Code Safety Scanner

Blocks dangerous patterns like:
- `rm -rf`, `del /f /s /q c:\`
- `exec()`, `eval()`
- `HKEY_LOCAL_MACHINE` (Registry access)
- Destructive system operations

If dangerous code is detected, a warning popup appears asking for permission before execution.

### 2. Error Retry Logic

```
Attempt 1: Run original code
  ? If fails
Attempt 2: Groq fixes code + retry
  ? If fails
Attempt 3: Groq fixes again + retry
  ? If still fails
Show error message with last error details
```

### 3. Status Bar Updates

- `Ready` - App is idle
- `Thinking...` - Calling Groq API to generate code
- `Running code...` - Executing Python script
- `AI is fixing the error...` - Calling Groq to fix failed code
- `Done ?` - Task completed successfully
- `Failed after 3 attempts ?` - Could not complete task

### 4. UI Interaction

- **Blue bubbles (right)** - Your messages
- **Dark bubbles (left)** - AI responses/results
- **Send button** - Sends message (or press Enter)
- **Disabled during processing** - Prevents double-sending
- **Auto-scroll** - Chat automatically scrolls to latest messages

---

## Important Configuration Files

### appsettings.json

Must be set to **Copy to Output Directory: Always** in the project file.

```json
{
  "GroqApiKey": "gsk_your_key_here"
}
```

? **Already configured** - The `.csproj` file has this setting.

### MainWindow.xaml

- Dark theme colors (#1e1e1e, #2d2d2d)
- Message bubbles with proper alignment
- Status bar at bottom
- Input area with Send button

### Services

1. **GroqService.cs** - Handles API calls to Groq
2. **PythonRunner.cs** - Executes Python scripts safely
3. **SafetyScanner.cs** - Validates code before execution

---

## Troubleshooting

### "API Key Missing" error on startup
- Open `appsettings.json`
- Make sure `GroqApiKey` is set to your actual API key
- Don't use placeholder text
- Save and restart the app

### "Network Error" when trying to send a message
- Check your internet connection
- Verify your API key is valid
- Make sure Groq servers are online (check status.groq.com)

### "Python not found" error
- Install Python from [python.org](https://www.python.org/)
- Make sure Python is in your PATH
- Restart the application after installation

### Code execution timeout
- The app waits 30 seconds for Python code to run
- If your code takes longer, it times out
- Try breaking the task into smaller parts

### "API Rate Limited" error
- You've sent too many requests too quickly
- Built-in rate limiter (1 second between requests) helps
- Wait a moment and try again

---

## Testing the Complete Flow

### Test Case: "create a folder called test on the desktop"

**Expected Python Code Generated:**
```python
try:
    import os
    import subprocess
    
    desktop_path = os.path.expanduser("~/Desktop")
    folder_path = os.path.join(desktop_path, "test")
    
    os.makedirs(folder_path, exist_ok=True)
    
    print(f"SUCCESS: Created folder at {folder_path}")
    exit(0)
except Exception as e:
    print(f"FAILED: {str(e)}")
    exit(1)
```

**Expected Result:**
- Blue message: "create a folder called test on the desktop"
- Dark message: "SUCCESS: Created folder at C:\Users\[YourName]\Desktop\test"
- Status: "Done ?"
- A new folder named "test" appears on your desktop

---

## Build & Deployment

### Prerequisites
- .NET 8 SDK installed
- Windows 10/11
- Python 3.7+ installed

### Build
```
The project is already configured and builds successfully with zero errors.
```

### Run
```
1. Press F5 in Visual Studio
2. Or run the exe from bin/Release/net8.0-windows/Mimir.exe
```

---

## Next Steps

1. ? Get your Groq API key from [console.groq.com](https://console.groq.com)
2. ? Add it to `appsettings.json`
3. ? Verify Python is installed
4. ? Run the app
5. ? Test with "create a folder called test on the desktop"
6. ? Try other tasks!

---

## Support

For issues with:
- **Groq API:** Visit [Groq Documentation](https://console.groq.com/docs)
- **Python:** Visit [Python.org](https://www.python.org/)
- **WPF/.NET:** Visit [Microsoft Docs](https://docs.microsoft.com/dotnet/)

---

**Your AI Desktop Assistant is ready to use! ??**
