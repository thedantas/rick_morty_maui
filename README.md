# 🚀 Rick and Morty MAUI App

A modern, cross-platform mobile application built with .NET MAUI that explores the Rick and Morty universe through the official [Rick and Morty API](https://rickandmortyapi.com/).

## 📱 Features

- **Character Explorer**: Browse through 826+ characters from the Rick and Morty universe
- **Real-time Search**: Find characters instantly with live search functionality
- **Character Details**: View detailed information including species, status, origin, and location
- **Modern UI**: Beautiful, responsive design with smooth animations
- **Cross-platform**: Runs on iOS, Android, and macOS
- **MVVM Architecture**: Clean, maintainable code structure

## 🏗️ Architecture

### **MVVM Pattern**
The application follows the Model-View-ViewModel (MVVM) pattern for clean separation of concerns:

- **Models**: Data structures representing API responses (`Character`, `Location`, `ApiResponse`)
- **Views**: XAML-based UI with data binding (`MainPage.xaml`)
- **ViewModels**: Business logic and data binding (`CharactersViewModel`)
- **Services**: API communication layer (`RickMortyApiService`)

### **Technology Stack**
- **.NET 8.0**: Latest LTS version for optimal performance
- **MAUI**: Multi-platform App UI for cross-platform development
- **CommunityToolkit.Mvvm**: Modern MVVM implementation with source generators
- **HttpClient**: RESTful API communication
- **System.Text.Json**: High-performance JSON serialization
- **XAML**: Declarative UI markup

## 🎨 User Interface

### **Design Principles**
- **Material Design**: Clean, modern interface following platform guidelines
- **Responsive Layout**: Adapts to different screen sizes and orientations
- **Color-coded Status**: Visual indicators for character status (Alive=Green, Dead=Red, Unknown=Orange)
- **Smooth Animations**: Fluid transitions and pull-to-refresh functionality

### **Key Components**
- **Header Section**: App branding with "Rick and Morty" title
- **Search Interface**: Intuitive search with instructional labels
- **Character Cards**: Rich cards displaying character images and information
- **Status Indicators**: Color-coded character status for quick identification

## 🔧 Technical Implementation

### **API Integration**
```csharp
public class RickMortyApiService : IRickMortyApiService
{
    public async Task<ApiResponse<Character>> GetCharactersAsync(int page = 1)
    {
        var response = await _httpClient.GetStringAsync($"character?page={page}");
        return JsonSerializer.Deserialize<ApiResponse<Character>>(response, _jsonOptions);
    }
}
```

### **MVVM Implementation**
```csharp
public partial class CharactersViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Character> _characters = new();
    
    [ObservableProperty]
    private bool _isBusy;
    
    public ICommand LoadCharactersCommand { get; }
    public ICommand SearchCharactersCommand { get; }
}
```

### **Dependency Injection**
```csharp
// Register Services
builder.Services.AddHttpClient<IRickMortyApiService, RickMortyApiService>(client =>
{
    client.BaseAddress = new Uri("https://rickandmortyapi.com/api/");
});

// Register ViewModels
builder.Services.AddTransient<CharactersViewModel>();
```

## 🧪 Testing

### **Unit Tests**
The project includes comprehensive unit tests using xUnit and Moq:

```csharp
[Fact]
public async Task GetCharactersAsync_ShouldReturnCharacters_WhenApiReturnsData()
{
    // Arrange
    var expectedCharacters = new List<Character>
    {
        new Character { Id = 1, Name = "Rick Sanchez", Status = "Alive", Species = "Human" }
    };
    
    // Act
    var result = await _apiService.GetCharactersAsync(1);
    
    // Assert
    Assert.NotNull(result);
    Assert.Equal(1, result.Results.Count);
}
```

### **Test Coverage**
- ✅ API Service Tests
- ✅ ViewModel Tests
- ✅ Data Model Tests
- ✅ Error Handling Tests

## 🚀 Getting Started

### **Prerequisites**
- .NET 8.0 SDK
- Visual Studio 2022 or Visual Studio for Mac
- Xcode (for iOS development)
- Android SDK (for Android development)

### **Installation**
1. Clone the repository:
```bash
git clone https://github.com/yourusername/rick-morty-maui.git
cd rick-morty-maui
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

### **Running the App**

#### **iOS Simulator**
```bash
dotnet build -f net8.0-ios
dotnet run -f net8.0-ios
```

#### **Android Emulator**
```bash
dotnet build -f net8.0-android
dotnet run -f net8.0-android
```

#### **macOS**
```bash
dotnet build -f net8.0-maccatalyst
dotnet run -f net8.0-maccatalyst
```

## 📊 API Integration

### **Rick and Morty API**
The app integrates with the official Rick and Morty API:
- **Base URL**: `https://rickandmortyapi.com/api/`
- **Characters Endpoint**: `/character`
- **Search Endpoint**: `/character/?name={searchTerm}`
- **Pagination**: Supports page-based navigation

### **Data Models**
```csharp
public class Character
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Status { get; set; }
    public string Species { get; set; }
    public string Gender { get; set; }
    public Location Origin { get; set; }
    public Location Location { get; set; }
    public string Image { get; set; }
    public List<string> Episodes { get; set; }
}
```

## 🎯 Performance Optimizations

- **Lazy Loading**: Characters loaded on-demand
- **Image Caching**: Efficient image loading and caching
- **JSON Serialization**: Optimized with System.Text.Json
- **Memory Management**: Proper disposal of resources
- **Async/Await**: Non-blocking UI operations

## 🔒 Security & Best Practices

- **HTTPS Only**: All API communications use secure connections
- **Input Validation**: Proper validation of user inputs
- **Error Handling**: Comprehensive error handling and user feedback
- **Dependency Injection**: Loose coupling for better testability
- **MVVM Pattern**: Clean architecture for maintainability

## 📱 Platform Support

| Platform | Status | Notes |
|----------|--------|-------|
| iOS | ✅ Supported | iOS 15.0+ |
| Android | ✅ Supported | API 21+ |
| macOS | ✅ Supported | macOS 10.15+ |
| Windows | 🔄 Planned | Windows 10+ |

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [Rick and Morty API](https://rickandmortyapi.com/) for providing the amazing API
- [.NET MAUI](https://docs.microsoft.com/en-us/dotnet/maui/) for the cross-platform framework
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) for MVVM utilities
- The Rick and Morty team for creating such an amazing show!

## 📞 Support

If you have any questions or need help, please:
- Open an issue on GitHub
- Check the documentation
- Review the code examples

---

**Made with ❤️ and .NET MAUI**