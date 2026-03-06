namespace DeviceFeat_Maui
{
    public partial class MainPage : TabbedPage
    {

        // Muistion tallennuspaikan alustaminen muuttujaksi

        string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "muistio.txt");

        string text = "";


        // Konstruktori, joka alustaa komponentit:
        public MainPage()
        {
            InitializeComponent();  // ladataan XAML

            // Asetusarvot

            // Sliderin arvoasteikko
            vahvistusKytkin.Minimum = 0;
            vahvistusKytkin.Maximum = 100;

            // Onko tiedostoa ennenstään olemassa
            bool doesExist = File.Exists(fileName);

            if (doesExist == true)
            {
                text = File.ReadAllText(fileName); // Lue tiedoston sisältö muuttujiin
                if (text.Length > 0)
                {
                    outputLabel.Text = text; // Näytä viesti, jos tiedosto löytyy
                }
                else
                {
                    outputLabel.Text = "Mitään ei ole tallennettu muistioon.";
                }
            }
            else
            {
                outputLabel.Text = "Tervetuloa uudelle käyttäjälle!";
            }
        }

        //--------------MUISTION TOIMINNOT:--------------------

        // Muistiinpanon tallennus

        private void tallennusNappi_Clicked(object sender, EventArgs e)
        {
            text = text + Environment.NewLine + inputKentta.Text; // Lisätään uusi teksti vanhan perään, ja rivinvaihto
            File.WriteAllText(fileName, text); // Tallennetaan teksti tiedostoon
            outputLabel.Text = text; // Näytä tallennettu teksti
            inputKentta.Text = ""; // Tyhjennetään syötekenttä
        }

        private void poistoNappi_Clicked(object sender, EventArgs e)
        {
            poistoNappi.IsVisible = false; // Piilota poistonappi
            vahvistusInfo.IsVisible = true; // Näytä vahvistustiedot
            vahvistusKytkin.IsVisible = true; // Näytä vahvistus-kytkin
        }


        private void vahvistusKytkin_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            if (vahvistusKytkin.Value > 90) // Jos vahvistus-kytkin on yli 90, poista tiedosto
            {
                //Vibration.Vibrate(); // Värisee, kun vahvistus-kytkin on riittävästi oikealla

                vahvistusKytkin.Value = 0; // Nollaa vahvistus-kytkin
                text = ""; // Nollaa teksti-muuttuja
                File.WriteAllText(fileName, text); // Kirjoita tyhjä teksti tiedostoon (poistaa vanhan sisällön)
                outputLabel.Text = "";
                vahvistusKytkin.IsVisible = false; // Piilota vahvistus-kytkin
                vahvistusInfo.IsVisible = false; // Piilota vahvistustiedot
                poistoNappi.IsVisible = true; // Näytä poistonappi uudestaan
            }
        }



        private async void valo_nappi_on_Clicked(object sender, EventArgs e)
        {
            if (Battery.ChargeLevel < 0.05) // Tarkistaa akun varaustason ennen kuin käyttää taskulamppua
            {
                Vibration.Vibrate();  // Värisee, jos akku on alle 5%
                await DisplayAlert("Akku vähissä", "En halua käyttää akkuasi loppuun.", "OK");
            }
            else
            {
                await Flashlight.Default.TurnOnAsync();
                valo_nappi_off.IsVisible = true;
                valo_nappi_on.IsVisible = false;
            }
        }

        private async void valo_nappi_off_Clicked(object sender, EventArgs e)
        {
            await Flashlight.Default.TurnOffAsync();
            valo_nappi_off.IsVisible = false;
            valo_nappi_on.IsVisible = true;
        }
    }

}
