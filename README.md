# SharpScheduler - C# & .NET Weekly Learning Schedule Planner

## Overview

SharpScheduler is a comprehensive WPF desktop application designed for advanced C# and .NET learning schedule management. This professional-grade application helps students and developers plan, organize, and track their weekly learning goals and progress with sophisticated features including intelligent topic suggestions, advanced week navigation, suggestion management, hybrid checkbox validation, and robust data persistence.

## 🚀 Key Features

- **📅 Weekly Schedule Management**: Intuitive calendar view with day-by-day task organization and enhanced week navigation
- **📝 Advanced Task Management**: Create, edit, delete, and track learning tasks with multiple difficulty levels
- **📊 Progress Visualization**: Real-time completion statistics, percentage tracking, and visual indicators
- **🧠 Advanced Suggestion System**: Complete suggestion lifecycle management with intelligent recommendations
- **👤 User Profile Management**: Comprehensive profile with learning goals and progress tracking
- **💾 Robust Data Persistence**: Complete JSON file management with error handling and multiple sample datasets
- **🎯 Smart Task Validation**: Hybrid checkbox approach with traditional disabled styling and user-friendly validation messages
- **🔄 Enhanced Week Navigation**: Week search functionality with task summaries and completion statistics
- **🔍 Suggestion Search & Filter**: Category-based filtering and keyword search for suggestions
- **🔄 Task-Suggestion Conversion**: Bidirectional conversion between tasks and suggestions for flexible planning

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
│   ├── LearningTask.cs           # Core learning task record with ISchedulable
│   ├── User.cs                   # User profile with weekly goals and property notifications
│   ├── Suggestion.cs             # Learning topic suggestions with advanced features
│   ├── ApplicationData.cs        # Data container for JSON serialization
│   └── WeekSummary.cs            # Week navigation summary with task statistics
├── Services/
│   ├── DataService.cs           # Advanced data persistence with async operations
│   ├── DataServiceException.cs  # Custom exception handling for data operations
│   └── SuggestionService.cs     # Intelligent recommendation engine with analytics
├── Views/
│   ├── TaskDetailsWindow.xaml   # Advanced task editing dialog with suggestion conversion
│   ├── TaskDetailsWindow.xaml.cs
│   ├── SuggestionDetailsWindow.xaml  # Comprehensive suggestion management dialog
│   └── SuggestionDetailsWindow.xaml.cs
├── Converters/
│   ├── NullToBoolConverter.cs   # XAML null-to-boolean converter
│   └── CompletionToBrushConverter.cs # Visual completion status indicators
├── bin/Debug/net9.0-windows/
│   ├── basic-sample.json        # Beginner-friendly sample data
│   ├── learning-schedule.json   # Advanced C# 15-day curriculum
│   └── comprehensive-learning-schedule.json # Extended course content
├── MainWindow.xaml              # Main application UI with 5 tabs and hybrid checkbox validation
├── MainWindow.xaml.cs           # Main window logic with advanced event handling
└── App.xaml                     # Application resources and custom styling
```

## 🔧 Key Components

### LearningTask Model

The `LearningTask` is implemented as a C# record with `ISchedulable` interface and advanced features:

- **Title**: Task name and identifier with property change notifications
- **Description**: Detailed learning objectives
- **Scheduled Date**: Calendar integration with week view
- **Completion Status**: Progress tracking with visual indicators and validation
- **Topic Level**: Beginner, Intermediate, or Advanced difficulty levels
- **CanBeCompleted**: Smart validation preventing completion of future tasks
- **Tuple Support**: GetSummary() method returning tuple data for analytics

### User Profile Management

Comprehensive user profile system with `INotifyPropertyChanged`:

- **Name**: User identification with real-time updates
- **Email**: Contact information with property binding
- **Learning Goals**: Multi-line learning objectives with validation
- **Weekly Goal**: Target number of tasks to complete per week

### Advanced Suggestion System

Complete suggestion lifecycle management with:

- **Suggestion Model**: Full suggestion entity with categories, keywords, and priorities
- **SuggestionService**: Intelligent recommendation engine with analytics
- **SuggestionDetailsWindow**: Comprehensive editing dialog with validation
- **Bidirectional Conversion**: Tasks ↔ Suggestions with user workflow support
- **Search & Filter**: Category-based filtering and keyword search functionality
- **Tuple Analytics**: GetSuggestionAnalyticsAsync() and GetRankedSuggestionsAsync()

### Enhanced Week Navigation

Advanced week management system featuring:

- **WeekSummary Model**: Week data with task counts and completion statistics
- **Enhanced Navigation**: Week search with task summaries
- **Visual Indicators**: Progress bars and completion percentages
- **Task Overview**: Quick preview of tasks in each week

### Hybrid Checkbox Validation System

Innovative approach combining traditional WPF styling with user-friendly validation:

- **Traditional Disabled Appearance**: Future task checkboxes appear grayed out using standard WPF IsEnabled binding
- **Smart Event Handling**: PreviewMouseDown on parent Border containers captures clicks on disabled checkboxes
- **User-Friendly Messages**: Detailed validation messages showing task title and scheduled date
- **Clean Visual Design**: Maintains standard WPF disabled styling while providing helpful feedback
- **Implementation**: `CheckBoxContainer_PreviewMouseDown` event handler with `CanBeCompleted` property binding

### Main Interface Tabs

The application features a comprehensive 5-tab interface:

1. **📅 Weekly Schedule**: Calendar view with day-by-day task organization and hybrid validation
2. **📝 Task Management**: Complete CRUD operations with enhanced task details window
3. **📊 Progress**: Real-time statistics, completion visualization, and analytics
4. **🧠 Suggestion Management**: Full suggestion lifecycle with search, filter, and category management
5. **👤 Profile**: User information and learning goals management

### Advanced Data Persistence

Robust JSON-based data management with:

- **Error Handling**: Custom DataServiceException for graceful error recovery
- **File Operations**: New, Open, Save, Save As functionality with async operations
- **Sample Data**: Three comprehensive JSON files for different learning scenarios
- **Async Operations**: Non-blocking file I/O with proper exception handling
- **Data Integrity**: Comprehensive validation and error recovery mechanisms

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
2. **Navigate** to e → Open
3. **Select** o   - `test-schedule-with-suggestions.json` - Basic learning schedule with suggestions.j   - `csharp-course-schedule.json` - Advanced C# 6 month course scheduleson` - Extended course content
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

1. Go to the **"Suggestion Management"** tab
2. Click **"Refresh Suggestions"** to get personalized recommendations based on completed tasks
3. Use **search functionality** to find specific topics
4. **Filter by category** using the dropdown menu
5. **Add new suggestions** with the "Add New Suggestion" button
6. **Edit existing suggestions** by selecting and clicking "Edit Suggestion"
7. **Add suggestions to calendar** by clicking "Add to Calendar" on any suggestion
8. **Convert tasks to suggestions** using the "Send to Suggestions" feature in task details

### Advanced Week Navigation

1. Navigate to the **"Weekly Schedule"** tab
2. Use the **enhanced week selector** to jump to specific weeks with tasks
3. **Search weeks** using the search box to find weeks containing specific tasks
4. View **week summaries** with task counts and completion percentages
5. **Click on week summaries** to quickly navigate to that week

### Managing Suggestions

1. Navigate to the **"Suggestion Management"** tab for complete suggestion lifecycle
2. **Search suggestions** by title, description, or keywords
3. **Filter by category** (C# Fundamentals, Advanced C#, WPF/XAML, etc.)
4. **Add new suggestions** with comprehensive details:
   - Title and description
   - Category classification
   - Difficulty level (Beginner/Intermediate/Advanced)
   - Priority level (1-5 scale)
   - Keywords and prerequisites
   - Estimated duration
5. **Edit existing suggestions** with full validation
6. **Convert suggestions to scheduled tasks** with user-selectable dates
7. **Remove suggestions** that are no longer relevant

### Task Validation Features

The application includes an innovative **hybrid checkbox validation system**:

- **Future Task Prevention**: Tasks scheduled for future dates appear with grayed-out checkboxes
- **User-Friendly Feedback**: Clicking on disabled checkboxes shows detailed validation messages
- **Smart Validation Messages**: Include task title, scheduled date, and helpful explanation
- **Traditional WPF Styling**: Maintains standard disabled appearance for consistency
- **Seamless User Experience**: Clear visual feedback without breaking application flow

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

## 🎓 Advanced Learning Topics & Modern C# Features

The SuggestionService includes intelligent recommendations for 20+ advanced C# and .NET topics with comprehensive categorization:

### Language Features

- **Advanced LINQ Operators** (GroupJoin, Zip, SelectMany, custom operators)
- **Custom Generic Constraints** with where clauses and multiple constraints  
- **Expression Trees** for meta-programming and dynamic query building
- **Custom Attributes & Reflection** for runtime inspection and code generation
- **Tuple Deconstruction** with practical implementation examples
- **Pattern Matching** with switch expressions and property patterns

### Performance & Memory Management

- **Parallel LINQ (PLINQ)** for multi-core optimization and performance tuning
- **Memory Management & Spans** (`Span<T>`, `Memory<T>`, `ReadOnlySpan<T>`)
- **Performance Profiling** and optimization techniques with benchmarking
- **Async Enumerable** (`IAsyncEnumerable<T>`) for streaming data scenarios

### Asynchronous Programming

- **Advanced Async Patterns** (ValueTask, ConfigureAwait, async disposal)
- **Task Parallel Library** with advanced coordination primitives
- **Advanced Delegate Patterns** (Func, Action, Predicate with closures)
- **Concurrent Collections** for thread-safe operations

### WPF & UI Development

- **Advanced WPF Binding** scenarios with complex data transformations
- **WPF Custom Controls** with dependency properties and routed events
- **MVVM Advanced Patterns** with commanding, validation, and view model composition
- **Data Template Selectors** and advanced UI virtualization

### Architecture & Design Patterns

- **Dependency Injection Patterns** and IoC container implementation
- **Design Pattern Implementation** (Command, Strategy, Observer, Factory)
- **API Design Best Practices** with versioning and documentation
- **Clean Architecture** principles with separation of concerns

### Modern C# Features Demonstrated

The application showcases practical usage of:

- **C# Records** with immutable data and value semantics
- **Tuple Return Types** for multi-value method returns
- **Pattern Matching** in suggestion ranking algorithms
- **Async/Await** throughout the application for non-blocking operations
- **LINQ Query Syntax** for data filtering and transformation
- **Generic Constraints** in service layer implementations
- **Property Expressions** for property change notifications

## 🛠️ Technical Implementation Features

- ✅ **Professional MVVM Architecture** with proper separation of concerns and advanced data binding
- ✅ **Advanced Data Binding** with ObservableCollection, INotifyPropertyChanged, and two-way binding
- ✅ **Custom XAML Converters** for UI data transformation (NullToBoolConverter, CompletionToBrushConverter)
- ✅ **Robust Exception Handling** with custom DataServiceException and graceful error recovery
- ✅ **Intelligent Recommendation Engine** analyzing completion patterns with tuple-based analytics
- ✅ **Comprehensive JSON Persistence** with async file operations and data integrity validation
- ✅ **Real-time UI Updates** with property change notifications and collection change events
- ✅ **Enhanced Week Navigation Logic** with WeekSummary model and advanced date calculations
- ✅ **Multiple Sample Data Integration** with three different learning scenarios
- ✅ **Hybrid Checkbox Validation** combining traditional WPF styling with user-friendly validation messages
- ✅ **Advanced Suggestion Management** with full CRUD operations, search, and category filtering
- ✅ **Task-Suggestion Bidirectional Conversion** for flexible learning path planning
- ✅ **Modern C# Feature Integration** including records, tuples, pattern matching, and async/await
- ✅ **Professional Event Handling** with PreviewMouseDown for sophisticated user interaction
- ✅ **Comprehensive Validation System** preventing future task completion with detailed user feedback

## 🚀 Future Enhancement Opportunities

- **Database Integration** with Entity Framework Core for multi-user data persistence
- **Cloud Synchronization** with Azure services for cross-device access
- **Advanced Analytics Dashboard** with learning pattern analysis and progress visualization
- **Resource Integration** with direct links to documentation and learning materials
- **Smart Notification System** for task reminders and deadline alerts
- **Multi-user Support** with role-based access control and team collaboration
- **Mobile Companion App** development with cross-platform synchronization
- **AI-Enhanced Suggestions** with machine learning algorithms for personalized recommendations
- **Export Functionality** for PDF reports and learning progress documentation
- **Integration APIs** for connecting with external learning platforms and tools

## 🎯 Educational Purpose & Learning Outcomes

Created as an **Advanced C# & .NET Learning Project** demonstrating:

### Core Concepts

- Modern WPF development practices with MVVM architecture
- Advanced C# language features (records, tuples, pattern matching)
- Asynchronous programming with async/await patterns
- Generic programming with type constraints and interfaces

### Design Patterns & Architecture

- Model-View-ViewModel (MVVM) implementation
- Service layer pattern with dependency injection
- Repository pattern for data access
- Observer pattern with INotifyPropertyChanged

### Advanced Features

- Custom exception handling and error recovery
- JSON serialization with System.Text.Json
- Advanced LINQ queries and data transformation
- Event-driven programming with routed events
- Data binding with converters and validation

### User Experience Design

- Hybrid validation approaches balancing functionality and usability
- Professional WPF styling and visual design
- Intuitive navigation and workflow design
- Accessibility considerations with keyboard and screen reader support

This project serves as a comprehensive demonstration of modern C# development practices, making it an excellent learning resource for developers advancing their skills in .NET desktop application development.

---

**SharpScheduler** - Empowering your C# and .NET learning journey with intelligent planning and progress tracking! 🚀
