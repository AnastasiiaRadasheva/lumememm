using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;
namespace Lumememm;

public partial class lumememm : ContentPage
{
    Frame head, body2, body3;
    BoxView hat, hat1;
    AbsoluteLayout snowmanLayout;
    Label opacityLabel;
    Label speedLabel;
    Picker picker;
    Label actionLabel;
    Slider opacitySlider;
    Stepper speedStepper;
    bool isdansing = false;
    bool isNightMode = false;
    bool isMelted = false;
    Random random = new Random();

    public lumememm()
    {
        BackgroundColor = Colors.SkyBlue;

        picker = new Picker { Title = "Vali tegevus" };
        picker.Items.Add("Peida lumememm");
        picker.Items.Add("Näita lumememm");
        picker.Items.Add("Muuda värvi");
        picker.Items.Add("Muuda mütsi värv");
        picker.Items.Add("Sulata");
        picker.Items.Add("Tantsi");
        picker.Items.Add("Ütle midagi");
        picker.Items.Add("Öörežiim");

        Button actionButton = new Button { Text = "Käivita tegevus" };
        actionButton.Clicked += OnActionClicked;

        actionLabel = new Label
        {
            Text = "Valitud tegevus:",
            FontSize = 18,
            HorizontalOptions = LayoutOptions.Center
        };

        opacitySlider = new Slider { Minimum = 0, Maximum = 1, Value = 1 };
        opacitySlider.ValueChanged += OnSliderChanged;

        speedStepper = new Stepper
        {
            Minimum = 100,
            Maximum = 2000,
            Increment = 100,
            Value = 500
        };

        snowmanLayout = CreateSnowman();

        opacityLabel = new Label { Text = "Läbipaistvus" };
        speedLabel = new Label { Text = "Kiirus" };

        Content = new VerticalStackLayout
                {
                    Padding = 10,
                    Spacing = 10,
                    Children =
            {
                picker,
                actionButton,
                actionLabel,
                opacityLabel,
                opacitySlider,
                speedLabel,
                speedStepper,
                snowmanLayout
            }
        };
    }

    private AbsoluteLayout CreateSnowman()
    {
        var layout = new AbsoluteLayout { HeightRequest = 400 };

        body3 = CreateCircle(120);
        body2 = CreateCircle(85);
        head = CreateCircle(60);

        AbsoluteLayout.SetLayoutBounds(body3, new Rect(0.5, 1, 200, 200));
        AbsoluteLayout.SetLayoutBounds(body2, new Rect(0.5, 0.65, 150, 150));
        AbsoluteLayout.SetLayoutBounds(head, new Rect(0.5, 0.4, 100, 100));

        AbsoluteLayout.SetLayoutFlags(body3, AbsoluteLayoutFlags.PositionProportional);
        AbsoluteLayout.SetLayoutFlags(body2, AbsoluteLayoutFlags.PositionProportional);
        AbsoluteLayout.SetLayoutFlags(head, AbsoluteLayoutFlags.PositionProportional);


        var eye1 = CreateCircleShape(10, Colors.Black);
        var eye2 = CreateCircleShape(10, Colors.Black);

        AbsoluteLayout.SetLayoutBounds(eye1, new Rect(0.47, 0.38, -1, -1));
        AbsoluteLayout.SetLayoutBounds(eye2, new Rect(0.53, 0.38, -1, -1));

        AbsoluteLayout.SetLayoutFlags(eye1, AbsoluteLayoutFlags.PositionProportional);
        AbsoluteLayout.SetLayoutFlags(eye2, AbsoluteLayoutFlags.PositionProportional);


        var button1 = CreateCircleShape(16, Colors.Black);
        var button2 = CreateCircleShape(16, Colors.Black);
        var button3 = CreateCircleShape(16, Colors.Black);

        AbsoluteLayout.SetLayoutBounds(button1, new Rect(0.5, 0.6, -1, -1));
        AbsoluteLayout.SetLayoutBounds(button2, new Rect(0.5, 0.7, -1, -1));
        AbsoluteLayout.SetLayoutBounds(button3, new Rect(0.5, 0.8, -1, -1));

        AbsoluteLayout.SetLayoutFlags(button1, AbsoluteLayoutFlags.PositionProportional);
        AbsoluteLayout.SetLayoutFlags(button2, AbsoluteLayoutFlags.PositionProportional);
        AbsoluteLayout.SetLayoutFlags(button3, AbsoluteLayoutFlags.PositionProportional);

        hat = new BoxView
        {
            Color = Colors.DarkGray,
            WidthRequest = 80,
            HeightRequest = 20,
           
        };

        AbsoluteLayout.SetLayoutBounds(hat, new Rect(0.5, 0.3, 80, 20));
        AbsoluteLayout.SetLayoutFlags(hat, AbsoluteLayoutFlags.PositionProportional);

        hat1 = new BoxView
        {
            Color = Colors.DarkGray,
            WidthRequest = 60,
            HeightRequest = 40
        };

        AbsoluteLayout.SetLayoutBounds(hat1, new Rect(0.5, 0.2, 60, 40));
        AbsoluteLayout.SetLayoutFlags(hat1, AbsoluteLayoutFlags.PositionProportional);

        var nose = new Polygon
        {
            Points = new PointCollection
            {
                new Point(0, 15),   // серединаслева 
                new Point(15, 5),     // верх справа
                new Point(15, 15)      // низ справа
            },
            Fill = Colors.Orange,
            WidthRequest = 25,
            HeightRequest = 15
        };
        AbsoluteLayout.SetLayoutBounds(nose, new Rect(0.5, 0.42, -1, -1));
        AbsoluteLayout.SetLayoutFlags(nose, AbsoluteLayoutFlags.PositionProportional);



        layout.Children.Add(body3);
        layout.Children.Add(body2);
        layout.Children.Add(head);
        layout.Children.Add(eye1);
        layout.Children.Add(eye2);
        layout.Children.Add(nose);
        layout.Children.Add(button1);
        layout.Children.Add(button2);
        layout.Children.Add(button3);
        layout.Children.Add(hat);
        layout.Children.Add(hat1);

        return layout;
    }
    private async Task DanceLoop(uint speed)
    {
        while (isdansing)
        {

            await snowmanLayout.TranslateTo(-50, 0, speed);
            await snowmanLayout.TranslateTo(50, 0, speed);
            await snowmanLayout.TranslateTo(0, 0, speed);
        }
    }
    private Frame CreateCircle(double size)
    {
        return new Frame
        {
            BackgroundColor = Colors.White,
            CornerRadius = (float)(size / 2),
            WidthRequest = size,
            HeightRequest = size,
            HasShadow = false
        };
    }
    private Ellipse CreateCircleShape(double size, Color color)
    {
        return new Ellipse
        {
            WidthRequest = size,
            HeightRequest = size,
            Fill = new SolidColorBrush(color)
        };
    }

    private async void OnActionClicked(object sender, EventArgs e)
    {
        if (picker.SelectedItem == null) return;

        string action = picker.SelectedItem.ToString();
        actionLabel.Text = "Valitud tegevus: " + action;
        uint speed = 2000-(uint)speedStepper.Value;

        switch (action)
        {
            case "Peida lumememm":
                snowmanLayout.IsVisible = false;
                break;

            case "Näita lumememm":
                snowmanLayout.IsVisible = true;
                break;

            case "Muuda värvi":
                var color = Color.FromRgb(random.Next(256), random.Next(256), random.Next(256));
                head.BackgroundColor = body2.BackgroundColor = body3.BackgroundColor = color;
                break;

            case "Muuda mütsi värv":
                hat.Color = Color.FromRgb(random.Next(256), random.Next(256), random.Next(256));
                hat1.Color = Color.FromRgb(random.Next(256), random.Next(256), random.Next(256));
                break;

            case "Sulata":
                SulataSnowman();
                break;

            case "Tantsi":
                isdansing = !isdansing;

                if (isdansing)
                    _ = DanceLoop(speed);

                break;

            case "Ütle midagi":
                await TextToSpeech.Default.SpeakAsync("Jõulud tulevad!");
                break;

            case "Öörežiim":
                ToggleNightMode();
                break;

        }
    }

    private async Task SulataSnowman()
    {
        if (!isMelted)
        {
            isMelted = true;

            await Task.WhenAll(
            snowmanLayout.ScaleTo(0.6, 1000),
            snowmanLayout.FadeTo(0, 1000),
            snowmanLayout.TranslateTo(0, 80, 1000)
        );
        }
        else
        {
            isMelted = false;

            await Task.WhenAll(
            snowmanLayout.ScaleTo(1, 1000),
            snowmanLayout.FadeTo(1, 1000),
            snowmanLayout.TranslateTo(0, 0, 1000)
        );
        }
    }
    private void OnSliderChanged(object sender, ValueChangedEventArgs e)
    {
        snowmanLayout.Opacity = e.NewValue;
    }

    private void ToggleNightMode()
    {
        isNightMode = !isNightMode;

        if (isNightMode)
        {
            BackgroundColor = Colors.Black;
            actionLabel.TextColor = Colors.White;
            opacityLabel.TextColor = Colors.White;
            speedLabel.TextColor = Colors.White;
            picker.TextColor = Colors.White;

        }
        else
        {
            BackgroundColor = Colors.SkyBlue;
            actionLabel.TextColor = Colors.Black;
            opacityLabel.TextColor = Colors.Black;
            speedLabel.TextColor = Colors.Black;
            picker.TextColor = Colors.Black;
        }
    }
}