using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WPF_TutorSearch.Controls;

public partial class RatingControl : UserControl
{
    public static readonly DependencyProperty RatingProperty =
        DependencyProperty.Register("Rating", typeof(double), typeof(RatingControl),
            new PropertyMetadata(0.0, OnRatingChanged));

    public double Rating
    {
        get => (double)GetValue(RatingProperty);
        set => SetValue(RatingProperty, value);
    }

    public event EventHandler<double>? RatingChanged;

    private List<TextBlock> _stars = new();

    public RatingControl()
    {
        InitializeComponent();
        _stars = new List<TextBlock> { star1, star2, star3, star4, star5 };

        for (int i = 0; i < _stars.Count; i++)
        {
            int index = i + 1;
            _stars[i].MouseLeftButtonDown += (s, e) =>
            {
                Rating = index;
                RatingChanged?.Invoke(this, Rating);
            };
        }

        UpdateStars();
    }

    private static void OnRatingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is RatingControl control)
            control.UpdateStars();
    }

    private void UpdateStars()
    {
        for (int i = 0; i < _stars.Count; i++)
        {
            _stars[i].Foreground = i < Rating
                ? new SolidColorBrush(Color.FromRgb(0xFF, 0xD7, 0x00)) 
                : new SolidColorBrush(Color.FromRgb(0x44, 0x44, 0x44)); 
        }
    }
}