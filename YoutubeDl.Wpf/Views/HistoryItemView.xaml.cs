using ReactiveUI;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using ReactiveUI.SourceGenerators;

namespace YoutubeDl.Wpf.Views;

/// <summary>
/// Interaction logic for HistoryItemView.xaml
/// </summary>
[RegisterView]
public partial class HistoryItemView
{
    public HistoryItemView()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            this.OneWayBind(ViewModel,
                viewModel => viewModel.Text,
                view => view.textBlock.Text)
                .DisposeWith(disposables);

            this.OneWayBind(ViewModel,
                viewModel => viewModel.IsDeleteButtonVisible,
                view => view.deleteButton.Visibility)
                .DisposeWith(disposables);

            this.BindCommand(ViewModel,
                viewModel => viewModel.DeleteItemCommand,
                view => view.deleteButton,
                Signal.Return(ViewModel))
                .DisposeWith(disposables);
        }, this.WhenAnyValue(x => x.ViewModel));
    }
}
