using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows;

namespace SubnetCalculator
{
    /// <summary>
    /// Hovedklasse for Subnet Calculator programmet
    /// Dette program kan beregne subnet informationer, konvertere IP-adresser til binær format,
    /// og hjælpe med netværksplanlægning
    /// Made by Omar Ghazal Omairi
    /// </summary>
    class Program
    {
        /// <summary>
        /// Hovedmetode - starter WPF applikationen
        /// </summary>
        /// <param name="args">Kommandolinje argumenter (ikke brugt i dette program)</param>
        [STAThread] // Krævet for WPF applikationer
        static void Main(string[] args)
        {
            // Start WPF applikationen
            // Dette åbner MainWindow.xaml som hovedvindue
            Application app = new Application();
            app.Run(new MainWindow());
        }
    }

    /// <summary>
    /// Klasse til beregning af subnet informationer og binær konvertering
    /// Denne klasse indeholder alle metoder til at beregne netværksadresser,
    /// broadcast adresser, antal hosts og konvertere til binær format
    /// Made by Omar Ghazal Omairi
    /// </summary>
    public class SubnetCalculator
    {
        // Konstanter til validering af input
        private const int MIN_OCTET = 0;    // Minimum værdi for en IP octet
        private const int MAX_OCTET = 255;  // Maksimum værdi for en IP octet
        private const int MIN_CIDR = 1;     // Minimum CIDR værdi
        private const int MAX_CIDR = 30;    // Maksimum CIDR værdi (praktisk grænse)

        /// <summary>
        /// Struktur til at holde alle subnet beregningsresultater
        /// Dette gør det nemt at returnere alle beregninger på én gang
        /// </summary>
        public struct SubnetResult
        {
            public string NetworkAddress;      // Netværksadresse (fx 192.168.1.0)
            public string BroadcastAddress;    // Broadcastadresse (fx 192.168.1.255)
            public int HostCount;              // Antal hosts der kan bruges i subnet
            public string IpBinary;            // IP-adresse i binær format
            public string SubnetMaskBinary;    // Subnetmaske i binær format
            public string SubnetMaskDecimal;   // Subnetmaske i decimal format
        }

        /// <summary>
        /// Validerer om en IP-adresse er gyldig
        /// Tjekker om IP-adressen kan parses og er IPv4 (ikke IPv6)
        /// </summary>
        /// <param name="ipAddress">IP-adressen der skal valideres</param>
        /// <returns>True hvis IP-adressen er gyldig, false hvis ikke</returns>
        public static bool IsValidIpAddress(string ipAddress)
        {
            // Tjek om IP-adressen kan parses til en gyldig IPAddress
            if (IPAddress.TryParse(ipAddress, out IPAddress ip))
            {
                // Tjek om det er IPv4 (ikke IPv6)
                // InterNetwork = IPv4, InterNetworkV6 = IPv6
                return ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork;
            }
            return false; // Hvis parsing fejler, er IP-adressen ugyldig
        }

        /// <summary>
        /// Validerer CIDR notation
        /// CIDR skal være mellem 0 og 32 for IPv4
        /// </summary>
        /// <param name="cidr">CIDR værdien der skal valideres</param>
        /// <returns>True hvis CIDR er gyldig, false hvis ikke</returns>
        public static bool IsValidCidr(int cidr)
        {
            // CIDR skal være mellem 0 og 32 for IPv4
            // 0 = ingen subnetmaske, 32 = kun én host
            return cidr >= 0 && cidr <= 32;
        }

        /// <summary>
        /// Konverterer en IP-adresse til binær format
        /// Hver octet (del af IP-adressen) konverteres til 8-bit binær
        /// </summary>
        /// <param name="ipAddress">IP-adressen der skal konverteres</param>
        /// <returns>IP-adressen i binær format (fx 11000000.10101000.00000001.00001010)</returns>
        public static string ConvertIpToBinary(string ipAddress)
        {
            // Valider input først
            if (!IsValidIpAddress(ipAddress))
                return "Ugyldig IP-adresse";

            // Parse IP-adressen til en IPAddress objekt
            IPAddress ip = IPAddress.Parse(ipAddress);
            
            // Hent bytes fra IP-adressen
            byte[] bytes = ip.GetAddressBytes();

            // Konverter hver byte til binær format
            List<string> binaryParts = new List<string>();
            foreach (byte b in bytes)
            {
                // Konverter byte til binær med 8 cifre (pad med 0'er foran)
                string binary = Convert.ToString(b, 2).PadLeft(8, '0');
                binaryParts.Add(binary);
            }

            // Sammensæt resultatet med punktum som separator
            return string.Join(".", binaryParts);
        }

        /// <summary>
        /// Konverterer CIDR til subnetmaske i binær format
        /// CIDR /24 bliver til 11111111.11111111.11111111.00000000
        /// </summary>
        /// <param name="cidr">CIDR værdien (fx 24)</param>
        /// <returns>Subnetmaske i binær format</returns>
        public static string ConvertCidrToBinaryMask(int cidr)
        {
            // Valider input først
            if (!IsValidCidr(cidr))
                return "Ugyldig CIDR";

            // Opret en 32-bit værdi med 1'ere i de første cidr positioner
            // 0xFFFFFFFF = alle 32 bits sat til 1
            uint mask = 0xFFFFFFFF;
            
            // Shift venstre for at få 0'er i de sidste (32-cidr) positioner
            mask = mask << (32 - cidr);

            // Konverter til bytes array
            byte[] bytes = BitConverter.GetBytes(mask);
            
            // Hvis systemet er little-endian, skal vi vende bytes om
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }

            // Konverter hver byte til binær format
            List<string> binaryParts = new List<string>();
            foreach (byte b in bytes)
            {
                string binary = Convert.ToString(b, 2).PadLeft(8, '0');
                binaryParts.Add(binary);
            }

            return string.Join(".", binaryParts);
        }

        /// <summary>
        /// Konverterer CIDR til subnetmaske i decimal format
        /// CIDR /24 bliver til 255.255.255.0
        /// </summary>
        /// <param name="cidr">CIDR værdien (fx 24)</param>
        /// <returns>Subnetmaske i decimal format</returns>
        public static string ConvertCidrToDecimalMask(int cidr)
        {
            // Valider input først
            if (!IsValidCidr(cidr))
                return "Ugyldig CIDR";

            // Opret en 32-bit værdi med 1'ere i de første cidr positioner
            uint mask = 0xFFFFFFFF;
            mask = mask << (32 - cidr);

            // Konverter til bytes array
            byte[] bytes = BitConverter.GetBytes(mask);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }

            // Konverter til decimal format (bare bytes som tal)
            return string.Join(".", bytes);
        }

        /// <summary>
        /// Beregner netværksadresse
        /// Netværksadresse = IP-adresse AND Subnetmaske
        /// </summary>
        /// <param name="ipAddress">IP-adressen (fx 192.168.1.10)</param>
        /// <param name="cidr">CIDR værdien (fx 24)</param>
        /// <returns>Netværksadressen (fx 192.168.1.0)</returns>
        public static string CalculateNetworkAddress(string ipAddress, int cidr)
        {
            // Valider input først
            if (!IsValidIpAddress(ipAddress) || !IsValidCidr(cidr))
                return "Ugyldig input";

            // Parse IP-adressen
            IPAddress ip = IPAddress.Parse(ipAddress);
            byte[] ipBytes = ip.GetAddressBytes();

            // Opret subnetmaske som bytes
            uint mask = 0xFFFFFFFF;
            mask = mask << (32 - cidr);
            byte[] maskBytes = BitConverter.GetBytes(mask);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(maskBytes);
            }

            // Beregn netværksadresse (IP AND Subnetmaske)
            // AND operation: 1 AND 1 = 1, alt andet = 0
            byte[] networkBytes = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                networkBytes[i] = (byte)(ipBytes[i] & maskBytes[i]);
            }

            return new IPAddress(networkBytes).ToString();
        }

        /// <summary>
        /// Beregner broadcastadresse
        /// Broadcastadresse = Netværksadresse OR Hostmaske
        /// </summary>
        /// <param name="ipAddress">IP-adressen (fx 192.168.1.10)</param>
        /// <param name="cidr">CIDR værdien (fx 24)</param>
        /// <returns>Broadcastadressen (fx 192.168.1.255)</returns>
        public static string CalculateBroadcastAddress(string ipAddress, int cidr)
        {
            // Valider input først
            if (!IsValidIpAddress(ipAddress) || !IsValidCidr(cidr))
                return "Ugyldig input";

            // Parse IP-adressen
            IPAddress ip = IPAddress.Parse(ipAddress);
            byte[] ipBytes = ip.GetAddressBytes();

            // Opret subnetmaske
            uint mask = 0xFFFFFFFF;
            mask = mask << (32 - cidr);
            byte[] maskBytes = BitConverter.GetBytes(mask);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(maskBytes);
            }

            // Opret hostmaske (invers af subnetmaske)
            // Hostmaske har 1'er hvor subnetmaske har 0'er
            byte[] hostMaskBytes = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                hostMaskBytes[i] = (byte)(~maskBytes[i]); // ~ = bitwise NOT
            }

            // Beregn broadcastadresse (Netværksadresse OR Hostmaske)
            // OR operation: 0 OR 0 = 0, alt andet = 1
            byte[] broadcastBytes = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                broadcastBytes[i] = (byte)((ipBytes[i] & maskBytes[i]) | hostMaskBytes[i]);
            }

            return new IPAddress(broadcastBytes).ToString();
        }

        /// <summary>
        /// Beregner antal hosts i subnet
        /// Formel: 2^(32-cidr) - 2 (minus netværks- og broadcastadresse)
        /// </summary>
        /// <param name="cidr">CIDR værdien (fx 24)</param>
        /// <returns>Antal hosts der kan bruges</returns>
        public static int CalculateHostCount(int cidr)
        {
            // Valider input først
            if (!IsValidCidr(cidr))
                return 0;

            // Antal host bits = 32 - cidr
            int hostBits = 32 - cidr;
            
            // Special cases for små subnets
            if (cidr == 32)
                return 1; // /32 = kun én host
            else if (cidr == 31)
                return 2; // /31 = 2 hosts (special case)
            else
                // Standard formel: 2^hostBits - 2
                // -2 fordi netværks- og broadcastadresse ikke kan bruges som hosts
                return (int)Math.Pow(2, hostBits) - 2;
        }

        /// <summary>
        /// Hovedmetode til at beregne alle subnet informationer
        /// Denne metode kalder alle andre metoder og samler resultaterne
        /// </summary>
        /// <param name="ipAddress">IP-adressen (fx 192.168.1.10)</param>
        /// <param name="cidr">CIDR værdien (fx 24)</param>
        /// <returns>SubnetResult med alle beregninger</returns>
        public static SubnetResult CalculateSubnet(string ipAddress, int cidr)
        {
            // Opret resultat struktur
            SubnetResult result = new SubnetResult();

            // Valider input først
            if (!IsValidIpAddress(ipAddress) || !IsValidCidr(cidr))
            {
                // Hvis input er ugyldigt, sæt alle felter til fejlbesked
                result.NetworkAddress = "Ugyldig input";
                result.BroadcastAddress = "Ugyldig input";
                result.HostCount = 0;
                result.IpBinary = "Ugyldig input";
                result.SubnetMaskBinary = "Ugyldig input";
                result.SubnetMaskDecimal = "Ugyldig input";
                return result;
            }

            // Beregn alle værdier ved at kalde de relevante metoder
            result.NetworkAddress = CalculateNetworkAddress(ipAddress, cidr);
            result.BroadcastAddress = CalculateBroadcastAddress(ipAddress, cidr);
            result.HostCount = CalculateHostCount(cidr);
            result.IpBinary = ConvertIpToBinary(ipAddress);
            result.SubnetMaskBinary = ConvertCidrToBinaryMask(cidr);
            result.SubnetMaskDecimal = ConvertCidrToDecimalMask(cidr);

            return result;
        }
    }

    /// <summary>
    /// Hovedvindue for subnet calculator programmet
    /// Denne klasse håndterer brugerinteraktionen og viser resultaterne
    /// Made by Omar Ghazal Omairi
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Konstruktør for MainWindow
        /// Initialiserer vinduet og starter loading animation
        /// </summary>
        public MainWindow()
        {
            // Initialiser UI komponenter fra XAML filen
            InitializeComponent();
            
            // Start loading animation når vinduet åbnes
            StartLoadingAnimation();
        }

        /// <summary>
        /// Starter loading animation og skjuler loading screen efter 3 sekunder
        /// Dette giver et professionelt indtryk når programmet starter
        /// Made by Omar Ghazal Omairi
        /// </summary>
        private async void StartLoadingAnimation()
        {
            // Animer progress bar fra 0 til 100%
            for (int i = 0; i <= 100; i += 2)
            {
                LoadingProgressBar.Value = i;
                await Task.Delay(30); // 30ms delay for smooth animation
            }
            
            // Simuler ekstra loading tid for bedre brugeroplevelse
            await Task.Delay(500);
            
            // Skjul loading screen og vis hovedvinduet
            LoadingScreen.Visibility = Visibility.Collapsed;
            
            // Sæt fokus på IP-adresse feltet når programmet starter
            // Dette gør det nemmere for brugeren at begynde at skrive
            IpAddressTextBox.Focus();
            
            // Tilføj event handler for Enter-tast på input felterne
            // Dette gør det muligt at beregne ved at trykke Enter
            IpAddressTextBox.KeyDown += InputTextBox_KeyDown;
            CidrTextBox.KeyDown += InputTextBox_KeyDown;
        }

        /// <summary>
        /// Event handler for når Enter-tasten trykkes i input felterne
        /// Dette gør det muligt at beregne uden at klikke på knappen
        /// </summary>
        /// <param name="sender">Det element der udløste eventet</param>
        /// <param name="e">Event argumenter</param>
        private void InputTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            // Hvis Enter-tasten trykkes
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                // Kald beregn metoden når Enter trykkes
                CalculateButton_Click(sender, e);
            }
        }

        /// <summary>
        /// Event handler for Beregn knappen
        /// Denne metode validerer input og beregner subnet informationer
        /// </summary>
        /// <param name="sender">Det element der udløste eventet</param>
        /// <param name="e">Event argumenter</param>
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Hent input fra tekstfelterne og fjern whitespace
                string ipAddress = IpAddressTextBox.Text.Trim();
                string cidrText = CidrTextBox.Text.Trim();

                // Valider at begge felter er udfyldt
                if (string.IsNullOrEmpty(ipAddress) || string.IsNullOrEmpty(cidrText))
                {
                    ShowErrorMessage("Begge felter skal være udfyldt!");
                    return;
                }

                // Valider og parse CIDR til et tal
                if (!int.TryParse(cidrText, out int cidr))
                {
                    ShowErrorMessage("CIDR skal være et tal mellem 0 og 32!");
                    return;
                }

                // Valider IP-adresse format
                if (!SubnetCalculator.IsValidIpAddress(ipAddress))
                {
                    ShowErrorMessage("Ugyldig IP-adresse format!");
                    return;
                }

                // Valider CIDR værdi
                if (!SubnetCalculator.IsValidCidr(cidr))
                {
                    ShowErrorMessage("CIDR skal være mellem 0 og 32!");
                    return;
                }

                // Beregn subnet informationer ved at kalde hovedmetoden
                var result = SubnetCalculator.CalculateSubnet(ipAddress, cidr);

                // Opdater UI med resultaterne
                UpdateResults(result);

                // Vis succes besked til brugeren
                ShowSuccessMessage("Beregning gennemført!");
            }
            catch (Exception ex)
            {
                // Hvis der opstår en uventet fejl, vis en fejlbesked
                ShowErrorMessage($"Der opstod en fejl: {ex.Message}");
            }
        }

        /// <summary>
        /// Opdaterer UI med beregningsresultaterne
        /// Denne metode sætter alle resultat tekstfelter med de beregnede værdier
        /// </summary>
        /// <param name="result">Resultatet fra subnet beregningen</param>
        private void UpdateResults(SubnetCalculator.SubnetResult result)
        {
            // Opdater netværksadresse
            NetworkAddressText.Text = result.NetworkAddress;

            // Opdater broadcastadresse
            BroadcastAddressText.Text = result.BroadcastAddress;

            // Opdater antal hosts med formatering (tusind separator)
            HostCountText.Text = $"{result.HostCount:N0} hosts";

            // Opdater binær konvertering med både IP og subnetmaske
            BinaryConversionText.Text = $"IP: {result.IpBinary}\n" +
                                      $"Subnetmaske: {result.SubnetMaskBinary}";

            // Opdater subnetmaske i både binær og decimal format
            SubnetMaskBinaryText.Text = $"Binær: {result.SubnetMaskBinary}\n" +
                                      $"Decimal: {result.SubnetMaskDecimal}";
        }

        /// <summary>
        /// Viser en fejlbesked til brugeren
        /// Bruger MessageBox til at vise fejlbeskeden
        /// </summary>
        /// <param name="message">Fejlbeskeden der skal vises</param>
        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Fejl", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Viser en succesbesked til brugeren
        /// Bruger MessageBox til at vise succesbeskeden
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
        /// Denne metode kaldes når brugeren lukker programmet
        /// </summary>
        /// <param name="e">Event argumenter</param>
        protected override void OnClosed(EventArgs e)
        {
            // Ryd op hvis nødvendigt (i dette program er der ikke noget at rydde op)
            // Men vi kalder base.OnClosed for at sikre korrekt lukning
            base.OnClosed(e);
        }
    }

    /// <summary>
    /// Hovedklassen for WPF applikationen
    /// Denne klasse håndterer applikationens start og afslutning
    /// Made by Omar Ghazal Omairi
    /// </summary>
    public partial class App : Application
    {
        // Applikationen starter her når programmet køres
        // Der er ikke behov for yderligere kode i denne klasse
        // da WPF håndterer det meste automatisk
        
        // Konstruktøren kaldes automatisk når applikationen starter
        // og MainWindow.xaml bliver vist som standard vindue
    }
}
