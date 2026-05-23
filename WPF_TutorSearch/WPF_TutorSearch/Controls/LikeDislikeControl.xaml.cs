using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WPF_TutorSearch.Controls;

public partial class LikeDislikeControl : UserControl
{
    public static readonly DependencyProperty LikesProperty =
        DependencyProperty.Register("Likes", typeof(int), typeof(LikeDislikeControl), new PropertyMetadata(0));

    public int Likes
    {
        get { return (int)GetValue(LikesProperty); }
        set { SetValue(LikesProperty, value); }
    }

    public static readonly DependencyProperty DislikesProperty =
        DependencyProperty.Register("Dislikes", typeof(int), typeof(LikeDislikeControl), new PropertyMetadata(0));

    public int Dislikes
    {
        get { return (int)GetValue(DislikesProperty); }
        set { SetValue(DislikesProperty, value); }
    }

    public static readonly DependencyProperty LikeCommandProperty =
        DependencyProperty.Register("LikeCommand", typeof(ICommand), typeof(LikeDislikeControl));

    public ICommand LikeCommand
    {
        get { return (ICommand)GetValue(LikeCommandProperty); }
        set { SetValue(LikeCommandProperty, value); }
    }

    public static readonly DependencyProperty DislikeCommandProperty =
        DependencyProperty.Register("DislikeCommand", typeof(ICommand), typeof(LikeDislikeControl));

    public ICommand DislikeCommand
    {
        get { return (ICommand)GetValue(DislikeCommandProperty); }
        set { SetValue(DislikeCommandProperty, value); }
    }

    public static readonly DependencyProperty CommandParameterProperty =
        DependencyProperty.Register("CommandParameter", typeof(object), typeof(LikeDislikeControl));

    public object CommandParameter
    {
        get { return GetValue(CommandParameterProperty); }
        set { SetValue(CommandParameterProperty, value); }
    }

    public LikeDislikeControl()
    {
        InitializeComponent();
    }
}
