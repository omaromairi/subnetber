using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;
using System.IO;

namespace SubnetCalculator
{
    /// <summary>
    /// Hovedvindue for subnet calculator programmet
    /// Made by Omar Ghazal Omairi
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Konstruktør for MainWindow
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            
            // Start loading animation
            StartLoadingAnimation();
        }

        /// <summary>
        /// Starter loading animation og skjuler loading screen efter 3 sekunder
        /// Made by Omar Ghazal Omairi
        /// </summary>
        private async void StartLoadingAnimation()
        {
            // Animer progress bar
            for (int i = 0; i <= 100; i += 2)
            {
                LoadingProgressBar.Value = i;
                await Task.Delay(30); // 30ms delay for smooth animation
            }
            
            // Simuler ekstra loading tid
            await Task.Delay(500);
            
            // Skjul loading screen
            LoadingScreen.Visibility = Visibility.Collapsed;
            
            // Sæt fokus på IP-adresse feltet når programmet starter
            IpAddressTextBox.Focus();
            
            // Tilføj event handler for Enter-tast på input felterne
            IpAddressTextBox.KeyDown += InputTextBox_KeyDown;
            CidrTextBox.KeyDown += InputTextBox_KeyDown;
        }

        /// <summary>
        /// Event handler for når Enter-tasten trykkes i input felterne
        /// </summary>
        private void InputTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                // Kald beregn metoden når Enter trykkes
                CalculateButton_Click(sender, e);
            }
        }

        /// <summary>
        /// Event handler for Beregn knappen
        /// </summary>
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Hent input fra tekstfelterne
                string ipAddress = IpAddressTextBox.Text.Trim();
                string cidrText = CidrTextBox.Text.Trim();

                // Valider at begge felter er udfyldt
                if (string.IsNullOrEmpty(ipAddress) || string.IsNullOrEmpty(cidrText))
                {
                    ShowErrorMessage("Begge felter skal være udfyldt!");
                    return;
                }

                // Valider og parse CIDR
                if (!int.TryParse(cidrText, out int cidr))
                {
                    ShowErrorMessage("CIDR skal være et tal mellem 0 og 32!");
                    return;
                }

                // Valider IP-adresse
                if (!SubnetCalculator.IsValidIpAddress(ipAddress))
                {
                    ShowErrorMessage("Ugyldig IP-adresse format!");
                    return;
                }

                // Valider CIDR
                if (!SubnetCalculator.IsValidCidr(cidr))
                {
                    ShowErrorMessage("CIDR skal være mellem 0 og 32!");
                    return;
                }

                // Beregn subnet informationer
                var result = SubnetCalculator.CalculateSubnet(ipAddress, cidr);

                // Opdater UI med resultaterne
                UpdateResults(result);

                // Vis succes besked
                ShowSuccessMessage("Beregning gennemført!");
            }
            catch (Exception ex)
            {
                // Hvis der opstår en fejl, vis en fejlbesked
                ShowErrorMessage($"Der opstod en fejl: {ex.Message}");
            }
        }

        /// <summary>
        /// Åbner DuckGame.html når "Spil TORES" knappen klikkes
        /// </summary>
        private void PlayToresButton_Click(object sender, RoutedEventArgs e)
        {
            OpenLocalHtmlRelative("DuckGame.html");
        }

        /// <summary>
        /// Åbner index.html når "Spil også" knappen klikkes
        /// </summary>
        private void PlayAlsoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenLocalHtmlRelative("index.html");
        }

        /// <summary>
        /// Finder og åbner en lokal HTML-fil relativt til appens base-mappe
        /// Søger både i app-mappen og én mappe op
        /// </summary>
        private void OpenLocalHtmlRelative(string fileName)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string candidate1 = Path.Combine(baseDir, fileName);
                string candidate2 = Path.Combine(Directory.GetParent(baseDir)?.FullName ?? baseDir, fileName);

                string targetPath = File.Exists(candidate1) ? candidate1 :
                                    File.Exists(candidate2) ? candidate2 : string.Empty;

                if (string.IsNullOrEmpty(targetPath))
                {
                    ShowErrorMessage($"Kunne ikke finde filen: {fileName}");
                    return;
                }

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = targetPath,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Kunne ikke åbne {fileName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Opdaterer UI med beregningsresultaterne
        /// </summary>
        /// <param name="result">Resultatet fra subnet beregningen</param>
        private void UpdateResults(SubnetCalculator.SubnetResult result)
        {
            // Opdater netværksadresse
            NetworkAddressText.Text = result.NetworkAddress;

            // Opdater broadcastadresse
            BroadcastAddressText.Text = result.BroadcastAddress;

            // Opdater antal hosts
            HostCountText.Text = $"{result.HostCount:N0} hosts";

            // Opdater binær konvertering
            BinaryConversionText.Text = $"IP: {result.IpBinary}\n" +
                                      $"Subnetmaske: {result.SubnetMaskBinary}";

            // Opdater subnetmaske i binær
            SubnetMaskBinaryText.Text = $"Binær: {result.SubnetMaskBinary}\n" +
                                      $"Decimal: {result.SubnetMaskDecimal}";
        }

        /// <summary>
        /// Viser en fejlbesked til brugeren
        /// </summary>
        /// <param name="message">Fejlbeskeden der skal vises</param>
        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Fejl", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Viser en succesbesked til brugeren
        /// </summary>
        /// <param name="message">Succesbeskeden der skal vises</param>
        private void ShowSuccessMessage(string message)
        {
            // Vi kunne også bruge en status bar eller lignende
            // For nu bruger vi bare en simpel MessageBox
            MessageBox.Show(message, "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Event handler for når vinduet lukkes
        /// </summary>
        protected override void OnClosed(EventArgs e)
        {
            // Ryd op hvis nødvendigt
            base.OnClosed(e);
        }
    }
}
