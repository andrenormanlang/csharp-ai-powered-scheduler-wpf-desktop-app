# SharpScheduler - Advanced C# & .NET Weekly Learning Schedule Planner

## Overview

SharpScheduler is a comprehensive WPF desktop application designed for advanced C# and .NET learning schedule management. This professional-grade application helps students and developers plan, organize, and track their weekly learning goals and progress with sophisticated features including intelligent topic suggestions, progress visualization, and robust data persistence.

## 🚀 Key Features

- **📅 Weekly Schedule Management**: Intuitive calendar view with day-by-day task organization
- **📝 Advanced Task Management**: Create, edit, delete, and track learning tasks with multiple difficulty levels
- **📊 Progress Visualization**: Real-time completion statistics, percentage tracking, and visual indicators
- **🧠 Suggestions**: Advanced topic recommendations
- **👤 User Profile Management**: Comprehensive profile with learning goals and progress tracking
- **💾 Robust Data Persistence**: Complete JSON file management with error handling and sample data
- **🎯 Learning Goal Tracking**: Set and monitor long-term learning objectives with deadlines
- **🔄 Week Navigation**: Seamless navigation between different weeks with date headers

## 🛠️ Technology Stack

- **Framework**: .NET 9.0
- **UI Framework**: Windows Presentation Foundation (WPF)
- **Architecture**: Model-View-ViewModel (MVVM) pattern with advanced data binding
- **Language**: C# 12 with latest language features
- **Serialization**: System.Text.Json for robust data persistence
- **Data Binding**: ObservableCollection with INotifyPropertyChanged
- **Exception Handling**: Custom DataServiceException for error management
- **Converters**: Custom XAML converters for UI data transformation

## 📁 Project Structure

```bash
SharpScheduler/
├── Models/
│   ├── LearningTask.cs           # Core learning task record with properties
│   ├── User.cs                   # User profile with learning goals
│   ├── LearningGoal.cs          # Individual learning goal tracking
│   └── ApplicationData.cs        # Data container for serialization
├── Services/
│   ├── DataService.cs           # Advanced data persistence with error handling
│   ├── DataServiceException.cs  # Custom exception handling
│   └── SuggestionService.cs     # Intelligent topic recommendation engine
├── Views/
│   ├── TaskDetailsWindow.xaml   # Task editing dialog
│   └── TaskDetailsWindow.xaml.cs
├── Converters/
│   ├── NullToBoolConverter.cs   # XAML null-to-boolean converter
│   └── CompletionToBrushConverter.cs # Visual completion indicators
├── bin/Debug/net9.0-windows/
│   ├── basic-sample.json        # Beginner-friendly sample data
│   ├── learning-schedule.json   # Advanced C# 15-day curriculum
│   └── comprehensive-learning-schedule.json # Extended course content
├── MainWindow.xaml              # Main application UI with tabs
├── MainWindow.xaml.cs           # Main window logic and event handling
└── App.xaml                     # Application resources and styling
```

## Key Components

## 🔧 Key Components

### LearningTask Model

The `LearningTask` is implemented as a C# record with advanced features:

- **Title**: Task name and identifier
- **Description**: Detailed learning objectives
- **Scheduled Date**: Calendar integration with week view
- **Completion Status**: Progress tracking with visual indicators
- **Topic Level**: Beginner, Intermediate, or Advanced difficulty levels

### User Profile Management

Comprehensive user profile system with:

- **Name**: User identification
- **Email**: Contact information
- **Learning Goals**: List of objectives with deadlines and completion tracking

### SuggestionService (Advanced Feature)

Intelligent recommendation engine that:

- Analyzes completed tasks for topic patterns
- Suggests relevant advanced topics (LINQ, Generics, Async, WPF, etc.)
- Provides personalized learning path recommendations
- Includes 20+ advanced C# and .NET topics

### Main Interface Tabs

The application features a professional tab-based interface:

1. **📅 Weekly Schedule**: Calendar view with day-by-day task organization
2. **📝 Task Management**: Complete CRUD operations for learning tasks
3. **📊 Progress**: Real-time statistics and completion visualization
4. **🧠 Suggestions**: AI-powered advanced topic recommendations
5. **👤 Profile**: User information and learning goals management

### Advanced Data Persistence

Robust JSON-based data management with:

- **Error Handling**: Custom DataServiceException for graceful error recovery
- **File Operations**: New, Open, Save, Save As functionality
- **Sample Data**: Three comprehensive JSON files for different learning levels
- **Async Operations**: Non-blocking file I/O with proper exception handling

## 🚀 Getting Started

### Prerequisites

- **.NET 9.0 SDK** or later
- **Visual Studio 2022** or **VS Code** with C# extension
- **Windows 10/11** (WPF requirement)

### Installation & Setup

1. **Clone or download** the repository
2. **Navigate** to the project directory
3. **Build** the project:

   ```bash
   dotnet build
   ```

4. **Run** the application:

   ```bash
   dotnet run
   ```

### 🎯 Quick Start with Sample Data

1. **Launch** the application
2. **Navigate** to File → Open
3. **Select** one of the sample JSON files:
   - `basic-sample.json` - Simple beginner tasks
   - `learning-schedule.json` - Advanced C# 15-day curriculum
   - `comprehensive-learning-schedule.json` - Extended course content
4. **Explore** the pre-populated tasks and features

## 📋 Usage Guide

### Adding a Learning Task

1. Navigate to the **"Task Management"** tab
2. Click **"Add Task"** button
3. Fill in the task details:
   - **Title**: Task name
   - **Description**: Learning objectives
   - **Date**: Schedule date
   - **Level**: Beginner, Intermediate, or Advanced
4. Click **"Save Task"**

### Managing Weekly Schedule

1. Use the **"Weekly Schedule"** tab for calendar view
2. Click **Previous/Next Week** buttons to navigate
3. **Click on any task** to open TaskDetailsWindow for editing
4. View tasks organized by day with completion indicators

### Tracking Progress

1. Navigate to the **"Progress"** tab for statistics
2. View **completion percentage** and task counts
3. **Mark tasks as completed** in Task Management or Weekly Schedule
4. Watch your progress update in real-time

### Getting Advanced Topic Suggestions

1. Go to the **"Suggestions"** tab
2. Click **"Refresh Suggestions"** to get personalized recommendations
3. View suggestions based on your completed tasks
4. Click **"Add to Schedule"** to add suggested topics to your learning plan

### Managing Your Profile

1. Navigate to the **"Profile"** tab
2. Enter your **name, email, and learning goals**
3. Set **deadlines for learning objectives**
4. Click **"Save Profile"** to persist changes

### File Operations

- **File → New**: Create a new empty schedule
- **File → Open**: Load existing JSON schedules
- **File → Save**: Save current progress
- **File → Save As**: Save with new filename

## 🎓 Advanced Learning Topics Supported

The SuggestionService includes intelligent recommendations for 20+ advanced C# and .NET topics:

### Language Features

- **Advanced LINQ Operators** (GroupJoin, Zip, SelectMany)
- **Custom Generic Constraints** with where clauses
- **Expression Trees** for meta-programming
- **Custom Attributes & Reflection** for runtime inspection

### Performance & Memory

- **Parallel LINQ (PLINQ)** for multi-core optimization
- **Memory Management & Spans** (`Span<T>, Memory<T>`)
- **Performance Profiling** and optimization techniques

### Asynchronous Programming

- **Advanced Async Patterns** (ValueTask, IAsyncEnumerable)
- **Advanced Delegate Patterns** (Func, Action, Predicate)

### WPF & UI Development

- **Advanced WPF Binding** scenarios
- **WPF Custom Controls** with dependency properties
- **MVVM Advanced Patterns** with commanding and validation

### Architecture & Design

- **Dependency Injection Patterns** and IoC containers
- **Design Pattern Implementation** (Command, Strategy, Observer)
- **API Design Best Practices** with versioning

## 🛠️ Technical Implementation Features

- ✅ **Professional MVVM Architecture** with proper separation of concerns
- ✅ **Advanced Data Binding** with ObservableCollection and INotifyPropertyChanged
- ✅ **Custom XAML Converters** for UI data transformation
- ✅ **Robust Exception Handling** with custom DataServiceException
- ✅ *** Recommendation Engine** analyzing completion patterns
- ✅ **Comprehensive JSON Persistence** with async file operations
- ✅ **Real-time UI Updates** with property change notifications
- ✅ **Week Navigation Logic** with date calculations
- ✅ **Sample Data Integration** with multiple test scenarios

## 🚀 Future Enhancement Opportunities

- **Database Integration** with Entity Framework Core
- **Cloud Synchronization** with Azure services
- **Advanced Analytics** and learning pattern analysis
- **Resource Integration** with documentation links
- **Notification System** for task reminders
- **Multi-user Support** with role-based access
- **Mobile Companion App** development
- **AI-Enhanced Suggestions** with machine learning

## 🎯 Educational Purpose

Created as an **Advanced C# & .NET Learning Project** demonstrating:

- Modern WPF development practices
- MVVM architectural pattern implementation
- Advanced C# language features
- Professional software development methodologies
- Clean code principles and best practices

---

**SharpScheduler** - Empowering your C# and .NET learning journey with intelligent planning and progress tracking! 🚀
