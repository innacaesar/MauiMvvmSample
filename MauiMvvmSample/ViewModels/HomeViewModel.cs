using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiMvvmSample.Models;
using MauiMvvmSample.Services;
using System.Collections.ObjectModel;

namespace MauiMvvmSample.ViewModels;

//[QueryProperty(nameof(User), "user")] //קישור בין המשתנה User לבין הפרמטר "user" שנשלח מהדף הקודם
public partial class HomeViewModel : ObservableObject
{
    private readonly IAuthService _authService;// Inject the IAuthService dependency
    private readonly IUserSession _userSession;// Inject the IUserSession dependency

    
    public User? CurrentUser => _userSession.CurrentUser;

    public HomeViewModel(IAuthService authService, IUserSession userSession)
    {
        _authService = authService;
        _userSession = userSession;

       
    }

    // Guide
    public ObservableCollection<GuidePage> Pages { get; } = new()
    {
        new GuidePage(
            "ברוכים הבאים!",
            "במדריך הזה נלמד את יסודות המשחק.",
            "monster.jpg"),

        new GuidePage(
            "איך שולטים בדמות?",
            "השתמשו בחצים כדי להזיז את הדמות.",
            "dotnet_bot.png"),

        new GuidePage(
            "אוספים מטבעות",
            "אספו מטבעות כדי לצבור נקודות.",
            "monster.jpg"),

        new GuidePage(
            "איך מנצחים?",
            "הגיעו לקו הסיום כדי לנצח!",
            "monster.jpg")
    };

    [ObservableProperty]
    private int currentIndex;

    public bool IsFirstPage => CurrentIndex == 0;

    public bool IsLastPage =>
        CurrentIndex == Pages.Count - 1;

    [RelayCommand]
    private void NextPage()
    {
        if (CurrentIndex < Pages.Count - 1)
            CurrentIndex++;
    }

    [RelayCommand]
    private void PreviousPage()
    {
        if (CurrentIndex > 0)
            CurrentIndex--;
    }
    partial void OnCurrentIndexChanged(int value)
    {
        OnPropertyChanged(nameof(IsFirstPage));
        OnPropertyChanged(nameof(IsLastPage));
    }


}
