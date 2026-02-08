using Microsoft.Maui.Controls;
namespace BlakeSzalapski_A4_BMICalc;

    public partial class MainPage : ContentPage
    {
        private string selectedGender = "";

        public MainPage()
        {
            InitializeComponent();
        }
        

        //Male and female selection with reactive borders
        private void Male_Tapped(object sender, EventArgs e)
        {
            selectedGender = "Male";
            MaleBorder.Stroke = Colors.Blue;
            FemaleBorder.Stroke = Colors.Transparent;
        }

        private void Female_Tapped(object sender, EventArgs e)
        {
            selectedGender = "Female";
            FemaleBorder.Stroke = Colors.Pink;
            MaleBorder.Stroke = Colors.Transparent;
        }


        private void OnSliderChanged(object sender, ValueChangedEventArgs e)
        {
            WeightLabel.Text = $"Weight: {WeightSlider.Value:F0} lbs";
            HeightLabel.Text = $"Height: {HeightSlider.Value:F0} in";
        }

        //height and weight sliders with bmi calculation.
        private void CalculateBMI_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedGender))
            {
                BMIResultLabel.Text = "Please select a gender and recalculate";
                return;
            }

            double weight = WeightSlider.Value;
            double height = HeightSlider.Value;

            if(height == 0)
            {
                BMIResultLabel.Text = "Height cannot be 0, select a new height";
                return;
            }

            double bmi = ((weight * 703) / (height * height));
            BMIResultLabel.Text = $"BMI: {bmi:F1}";

            string status = GetHealthStatus(bmi, selectedGender);
            StatusLabel.Text = $"Status: {status}";

            RecommendationLabel.Text = GetRecommendation(status);
        }

        //Health status per BMI result
        private string GetHealthStatus(double bmi, string gender)
        {
            if (gender == "Male")
            {
                if (bmi < 18.5) return "Underweight";
                if (bmi < 25) return "Normal Weight";
                if (bmi < 29) return "Overweight";
                else return "Obese";
            }

            else if (gender == "Female")
            {
                if (bmi < 18) return "Underweight";
                if (bmi < 24) return "Normal Weight";
                if (bmi < 29) return "Overweight";
                return "Obese";
            }

            return "Unknown";
        }

        //Health Recommendations per health status

        private string GetRecommendation(string status)
        {
            return status switch
            {
                "Underweight" => "Increase calorie intake with nutrient-rich (e.g., nuts, lean protein, whole grains). Incorporate strength training to " +
                "build muscle mass. Consult a nutritionist if needed.",

                "Normal Weight" => "Maintain a balanced diet with proteins, healthy fats, and fiber. Stay physically active with at least 150 minutes " +
                "of exercise per week. Keep regular check-ups to monitor overall health.",

                "Overweight" => "Reduce processed foods and focus on portion control. Engage in regular aerobic exercises (e.g., jogging, swimming) " +
                "and strength training. Drink plenty of water and track your progress.",

                "Obese" => "Consult a doctor for personalized guidance. Start with low-impact exercises (e.g., walking, cycling). " +
                "Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes. " +
                "Avoid sugary drinks and maintain a consistent sleep schedule.",
                _ => ""
            };
        }


    }


