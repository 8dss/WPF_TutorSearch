using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WPF_TutorSearch.Controls
{
    public partial class NumericUpDown : UserControl
    {
        public static readonly RoutedUICommand StepUpCommand = new RoutedUICommand(
            "Increase Value", "StepUp", typeof(NumericUpDown),
            new InputGestureCollection() { new KeyGesture(Key.Up) });

        public static readonly RoutedUICommand StepDownCommand = new RoutedUICommand(
            "Decrease Value", "StepDown", typeof(NumericUpDown),
            new InputGestureCollection() { new KeyGesture(Key.Down) });

        public static readonly DependencyProperty SearchNameProperty =
            DependencyProperty.RegisterAttached("SearchName", typeof(string), typeof(NumericUpDown),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault), 
                ValidateSearchName);

        public static string GetSearchName(DependencyObject obj) => (string)obj.GetValue(SearchNameProperty);
        public static void SetSearchName(DependencyObject obj, string value) => obj.SetValue(SearchNameProperty, value);

        private static bool ValidateSearchName(object value)
        {
            if (value is string str)
            {
                return str.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
            }
            return false;
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(decimal), typeof(NumericUpDown),
                new FrameworkPropertyMetadata(0m,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnValueChanged,
                    CoerceValue));

        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.Register("MinValue", typeof(decimal), typeof(NumericUpDown),
                new PropertyMetadata(0m));

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register("MaxValue", typeof(decimal), typeof(NumericUpDown),
                new PropertyMetadata(200m));

        public static readonly DependencyProperty StepProperty =
            DependencyProperty.Register("Step", typeof(decimal), typeof(NumericUpDown),
                new PropertyMetadata(1m));

        public decimal Value
        {
            get { return (decimal)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }
        public decimal MinValue
        {
            get { return (decimal)GetValue(MinValueProperty); }
            set { SetValue(MinValueProperty, value); }
        }
        public decimal MaxValue
        {
            get { return (decimal)GetValue(MaxValueProperty); }
            set { SetValue(MaxValueProperty, value); }
        }
        public decimal Step
        {
            get { return (decimal)GetValue(StepProperty); }
            set { SetValue(StepProperty, value); }
        }

        private static object CoerceValue(DependencyObject d, object baseValue)
        {
            var control = (NumericUpDown)d;
            decimal val = (decimal)baseValue;
            
           
            decimal currentMax = Math.Min(control.MaxValue, 200m);

            if (val < control.MinValue) return control.MinValue;
            if (val > currentMax) return currentMax; 
            return val;
        }

        public static readonly RoutedEvent StepButtonClickedEvent = 
            EventManager.RegisterRoutedEvent("StepButtonClicked", RoutingStrategy.Direct, 
                typeof(RoutedEventHandler), typeof(NumericUpDown));

        public static readonly RoutedEvent PreviewValueChangedEvent = 
            EventManager.RegisterRoutedEvent("PreviewValueChanged", RoutingStrategy.Tunnel, 
                typeof(RoutedPropertyChangedEventHandler<decimal>), typeof(NumericUpDown));

        public static readonly RoutedEvent ValueChangedEvent = 
            EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble, 
                typeof(RoutedPropertyChangedEventHandler<decimal>), typeof(NumericUpDown));

        public event RoutedEventHandler StepButtonClicked
        {
            add { AddHandler(StepButtonClickedEvent, value); }
            remove { RemoveHandler(StepButtonClickedEvent, value); }
        }
        public event RoutedPropertyChangedEventHandler<decimal> PreviewValueChanged
        {
            add { AddHandler(PreviewValueChangedEvent, value); }
            remove { RemoveHandler(PreviewValueChangedEvent, value); }
        }
        public event RoutedPropertyChangedEventHandler<decimal> ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (NumericUpDown)d;
            decimal oldValue = (decimal)e.OldValue;
            decimal newValue = (decimal)e.NewValue;

            var previewEventArgs = new RoutedPropertyChangedEventArgs<decimal>(oldValue, newValue, PreviewValueChangedEvent);
            control.RaiseEvent(previewEventArgs);

            if (previewEventArgs.Handled)
            {
                control.Dispatcher.BeginInvoke(new Action(() => control.SetCurrentValue(ValueProperty, oldValue)));
                return;
            }

            var eventArgs = new RoutedPropertyChangedEventArgs<decimal>(oldValue, newValue, ValueChangedEvent);
            control.RaiseEvent(eventArgs);
        }

        public NumericUpDown()
        {
            InitializeComponent();
            this.CommandBindings.Add(new CommandBinding(StepUpCommand, StepUpExecuted));
            this.CommandBindings.Add(new CommandBinding(StepDownCommand, StepDownExecuted));
            this.GotFocus += (s, e) => { PART_TextBox.Focus(); };
        }

        private void StepUpExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(StepButtonClickedEvent)); 
            Value += Step;
        }

        private void StepDownExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(StepButtonClickedEvent)); 
            Value -= Step;
        }
    }
}
