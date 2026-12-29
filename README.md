# Terminal3270.dll

## 概要 / Overview
[Open3270](https://github.com/Open3270/Open3270) を利用するWinForms用端末コントロールです。<br>
公開するコントロールは `Terminal3270` のみです。<br>

## ビルド環境 / Build Environment
- C# 5
- .NET Framework 4.8.1
- Windows 10 version 1809以降 / Windows 11
- WinForms

MS-DOS で `コンパイル.bat` を実行し、ビルドしてください。<br>
素のウィンドウズで実行できる環境であれば問題ありません。<br>
Open3270 は予めビルドして、Open3270.dll を用意してください。

```
📂 Terminal3270
 ├─📄 コンパイル.bat
 ├─📄 Open3270.dll          ※予めコンパイル／ビルドしてください。
 ├─📄 Terminal3270.dll      ※コンパイル.batで生成します。
 └─📂 src
    ├─📄 AssemblyInfo.cs
    ├─📄 Terminal3270Connection.cs
    ├─📄 Terminal3270Control.cs
    └─📄 Terminal3270Properties.cs
📂 Terminal3270Test
 ├─📄 コンパイル.bat
 ├─📄 Open3270.dll          ※予めコンパイル／ビルドしてください。
 ├─📄 Terminal3270.dll      ※予めコンパイル／ビルドしてください。
 ├─📄 app.ico
 └─📂 src
    └─📄 Program.cs
```

## ホストアプリでの利用 / Use in the Host Application

1. ホスト側をWindows Formsアプリケーション (.NET Framework 4.8.1) にします。
2. `Terminal3270.dll` への参照を追加します。
3. フォームに `Terminal3270` を配置します（コードから生成しても構いません）。

```csharp
using System;
using System.Windows.Forms;
using Terminal3270;

public partial class MainForm : Form
{
    private Terminal3270Control terminal;

    public MainForm()
    {
        InitializeComponent();

            // Terminal3270Control
            terminal = new Terminal3270Control();
            terminal.Location = new Point(10, 50);
            terminal.Size = new Size(880, 540);
            terminal.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            Controls.Add(terminal);
    }
}
```

### 実装画面 / Implementation Screen
<img src="./fig/sample.png">

## 公開API / Public API

- `Start(string commandLine)` : 指定したコマンドラインで起動
- `StartCommandPrompt()` : cmd.exeを起動
- `Write(string text)` : UTF-8で入力を送信
- `Stop()` : セッションを終了
- `IsRunning` : 起動状態
- `ProcessId` : プロセスID
- `ProcessStarted` / `ProcessExited` / `OutputReceived` / `ErrorOccurred`

## 注意
- カラー属性のハンドリングが上手くできていません。

## ライセンス / License

The MIT License (MIT)

Copyright 2026 Suzume-Code

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
