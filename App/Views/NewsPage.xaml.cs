using GamHubApp.ViewModels;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Messaging;
using GamHubApp.Services;
using GamHubApp.Services.ChangedMessages;

namespace GamHubApp.Views;

public partial class NewsPage : ContentPage
{
    private NewsViewModel _vm;
    private const int rButtonYStart = -10;
    private const int _searchbarEndingWidth = 270;
    private double _refreshButtonYPos;


    public NewsPage(NewsViewModel vm)
    {
        InitializeComponent();

        BindingContext = _vm = vm;

        refreshButton.TranslationY = rButtonYStart;

        WeakReferenceMessenger.Default.Register<UnnoticedArticlesChangedMessage>(this, async (r, m) =>
        {
            if (m.Count > 0)
                await ShowRefreshButton();
            else
                await RemoveRefreshButton();
        });

        WeakReferenceMessenger.Default.Register<ScrollMainPageChangedMessage>(this, (r, m) =>
        {
            ScrollFeed();
        });

    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        OnResume();
    }

    public void OnResume()
    {
        _vm.Resume().GetAwaiter();
    }


    public async void DisplayOfflineMessage(string msg = null)
    {
        var current = Connectivity.NetworkAccess;
        string message = "You're offline, please check if you're connected to the internet";
        if (current == NetworkAccess.Internet)
            message = $"You're offline: {msg.Replace("[Issue Handler]: ", string.Empty)}";

        await Snackbar.Make(message).Show();

      
    }
    /// <summary>
    /// Display any message
    /// </summary>
    /// <param name="msg">message to display</param>
    public async Task DisplayMessage(string msg = null)
    {
        await Snackbar.Make(msg).Show();
    }
    /// <summary>
    /// Method allowing the search bar animation
    /// </summary>
    /// <param name="toOpen">Wether or not the goal is to open or close the search</param>
    public void AnimateWidthSearchBar(bool toOpen)
    {
        double startingWidth = _searchbarEndingWidth;
        double endingWidth = 0;

        if (toOpen)
        {
            startingWidth = 0;
            endingWidth = _searchbarEndingWidth;
        }
        MainThread.BeginInvokeOnMainThread(() =>
        {
            // update the height of the layout with this call-back
            Action<double> callback = input => 
            { 
                searchBar.WidthRequest = input;
                if (toOpen)
                    entrySearch.Focus();
                else
                    entrySearch.Unfocus();

                entrySearch.IsEnabled = toOpen;
            };

            // pace at which animation proceeds
            uint rate = 30;

            // one second animation
            const uint length = 200;
            Easing easing = Easing.Linear;

            searchBar.Animate("invis", callback, startingWidth, endingWidth, rate, length, easing);
        });
    }

    private void OpenSearchButton_Clicked(object sender, EventArgs e)
    {
        OpenSearch();
    }
    /// <summary>
    /// Open the search header
    /// </summary>
    private void OpenSearch()
    {
        AnimateWidthSearchBar(true);
    }
    /// <summary>
    /// Close the search header
    /// </summary>
    private void CloseSearch()
    {
        AnimateWidthSearchBar(false);
        _vm.IsSearching = false;
    }

    private void CloseSearchButton_Clicked(object sender, EventArgs e)
    {
        CloseSearch();

        // Close the keyboard 
        entrySearch.Unfocus();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        OnResume();

        // Note: this is a workaround for a MAUI 10 bug that prevents the tabbar colours to set proper
        Dispatcher.Dispatch(() =>
        {
            Shell.SetTabBarBackgroundColor(this,
                (Color)Application.Current.Resources["LightDark"]);

            Shell.SetTabBarForegroundColor(this,
                (Color)Application.Current.Resources["Primary"]);

            Shell.SetTabBarTitleColor(this,
                (Color)Application.Current.Resources["Primary"]);

            Shell.SetTabBarUnselectedColor(this,
                (Color)Application.Current.Resources["UnselectedTabFont"]);
        });

    }

    /// <summary>
    /// Scroll the feed
    /// </summary>
    /// <param name="position">Position you order the feed to be. default 0 (all the way up)</param>
    public void ScrollFeed(int position = 0)
    {
        newsCollectionView.ScrollTo(position);
    }

    protected override bool OnBackButtonPressed()
    {
        if (_vm.IsSearching)
        {
            CloseSearch();
            return true;
        }
        return base.OnBackButtonPressed();
    }

    private void newsCollectionView_Scrolled(object sender, ItemsViewScrolledEventArgs e)
    {
        // FIguring out if the scroll is on top of the screen
        _vm.OnTopScroll = e.FirstVisibleItemIndex == 0;
    }

    /// <summary>
    /// Method to display the refresh button
    /// </summary>
    public async Task ShowRefreshButton()
    {
        await refreshButton.TranslateToAsync(0, _refreshButtonYPos, easing: Easing.BounceOut);
    }

    /// <summary>
    /// Method to remove the refresh button
    /// </summary>
    public async Task RemoveRefreshButton()
    {
        await refreshButton.TranslateToAsync(0, _refreshButtonYPos);
    }
}