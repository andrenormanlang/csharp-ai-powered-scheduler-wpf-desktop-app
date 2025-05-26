# SharpScheduler - Learning Progress Tracker

## Overview

SharpScheduler is a WPF desktop application designed to help users plan, organize, and track their weekly learning goals and progress in C# and .NET development. The application allows you to schedule learning topics and tasks for each day of the week, track completion status, and visualize your learning progress over time.

## Features

- **Weekly Task Planning**: Schedule learning tasks on specific days of the week
- **Task Management**: Create, edit, and mark tasks as completed
- **Progress Tracking**: Visualize your learning journey with completion statistics
- **User Profile**: Maintain a profile with your learning goals and preferences

## Technology Stack

- **Framework**: .NET 9
- **UI Framework**: Windows Presentation Foundation (WPF)
- **Architecture**: Model-View-ViewModel (MVVM) pattern
- **Language**: C# 12

## Project Structure
SharpScheduler/
├── Models/
│   ├── LearningTask.cs    # Learning task record with properties
│   └── User.cs            # User profile class
├── Converters/
│   └── NullToBoolConverter.cs  # XAML converter for null checks
├── MainWindow.xaml        # Main application UI
├── MainWindow.xaml.cs     # Main window logic
└── App.xaml               # Application resources
## Key Components

### LearningTask

The `LearningTask` is implemented as a C# record with the following properties:
- Title
- Description
- Scheduled Date
- Completion Status
- Topic Level (Intermediate or Advanced)

### User Profile

The application maintains a user profile with:
- Name
- Email
- Learning Goals

### Main Interface

The application is organized into four main tabs:

1. **Weekly Schedule**: Calendar view showing tasks scheduled for each day of the week
2. **Task Management**: Interface for creating and editing learning tasks
3. **Progress**: Visual representation of learning progress including completion rates
4. **Profile**: User information and learning goals management

## Getting Started

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022 or later

### Installation

1. Clone the repository:git clone https://github.com/yourusername/SharpScheduler.git
2. Open the solution file in Visual Studio
3. Build and run the application

## Usage

### Adding a Learning Task

1. Navigate to the "Task Management" tab
2. Click "Add Task" button
3. Fill in the task details (title, description, date, and level)
4. Click "Save Task"

### Tracking Progress

1. Go to the "Progress" tab to view your learning statistics
2. Mark tasks as completed in the Task Management section
3. Watch your progress percentage increase over time

### Managing Your Profile

1. Navigate to the "Profile" tab
2. Enter your name, email, and learning goals
3. Click "Save Profile"

## Future Enhancements

- Data persistence (save tasks to a file or database)
- Advanced topic suggestions based on completed tasks
- Weekly/monthly progress reports
- Integration with learning resources
- Reminders and notifications for scheduled tasks

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Acknowledgments

- Created as a learning project for C#/.NET development
- UI design inspired by modern WPF best practices