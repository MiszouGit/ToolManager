# Tool Manager

A reusable component for managing external programs in a .NET Windows Forms application.
It is modeled on the "External Tools" feature in Visual Studio 2005, and adds hotkeys, toolbar
buttons and images for each tool.

Published on CodeProject in August 2007 (C# 2.0, .NET 2.0). The full article is in
[Docs/ToolManager.html](Docs/ToolManager.html).

![The Tool Manager editor](Docs/ToolManagerEditor.png)

## Features

- Users add, edit and reorder their own tools; they are saved to an XML file.
- Application-defined macros, such as `$(SearchTerm)` or `$(Date)`, for a tool's command,
  arguments and initial folder. The application supplies a delegate that expands them.
- A hotkey and an image for each tool, and an option to show it on the toolbar.
- An option to prompt for a tool's arguments each time it runs.
- Fixed tools, loaded from a separate file, that users cannot change.
- One call each to build the Tools menu and toolbar.

## Projects

- `ToolManager`: the component (`Miszou.ToolManager` namespace).
- `ToolManagerDemo`: the sample application the article walks through.

Open `ToolManagerDemo.sln` in Visual Studio. The demo uses the
[Silk icons](http://www.famfamfam.com/lab/icons/silk/) by Mark James.

## License

[MIT](LICENSE). The Silk icons are the work of Mark James and are covered by their own license.
