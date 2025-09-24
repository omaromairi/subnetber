using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace SubnetCalculator
{
    /// <summary>
    /// Klasse til beregning af subnet informationer og binær konvertering
    /// Made by Omar Ghazal Omairi
    /// </summary>
    public class SubnetCalculator
    {
        // Konstanter til validering
        private const int MIN_OCTET = 0;
        private const int MAX_OCTET = 255;
        private const int MIN_CIDR = 1;
        private const int MAX_CIDR = 30;
        /// <summary>
        /// Struktur til at holde subnet resultater
        /// </summary>
        public struct SubnetResult
        {
            public string NetworkAddress;      // Netværksadresse
            public string BroadcastAddress;    // Broadcastadresse
            public int HostCount;              // Antal hosts
            public string IpBinary;            // IP i binær format
            public string SubnetMaskBinary;    // Subnetmaske i binær format
            public string SubnetMaskDecimal;   // Subnetmaske i decimal format
        }

        /// <summary>
        /// Validerer om en IP-adresse er gyldig
        /// </summary>
        /// <param name="ipAddress">IP-adressen der skal valideres</param>
        /// <returns>True hvis IP-adressen er gyldig</returns>
        public static bool IsValidIpAddress(string ipAddress)
        {
            // Tjek om IP-adressen kan parses
            if (IPAddress.TryParse(ipAddress, out IPAddress ip))
            {
                // Tjek om det er IPv4 (ikke IPv6)
                return ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork;
            }
            return false;
        }

        /// <summary>
        /// Validerer CIDR notation
        /// </summary>
        /// <param name="cidr">CIDR værdien</param>
        /// <returns>True hvis CIDR er gyldig</returns>
        public static bool IsValidCidr(int cidr)
        {
            // CIDR skal være mellem 0 og 32 for IPv4
            return cidr >= 0 && cidr <= 32;
        }

        /// <summary>
        /// Konverterer en IP-adresse til binær format
        /// </summary>
        /// <param name="ipAddress">IP-adressen der skal konverteres</param>
        /// <returns>IP-adressen i binær format</returns>
        public static string ConvertIpToBinary(string ipAddress)
        {
            if (!IsValidIpAddress(ipAddress))
                return "Ugyldig IP-adresse";

            // Parse IP-adressen
            IPAddress ip = IPAddress.Parse(ipAddress);
            byte[] bytes = ip.GetAddressBytes();

            // Konverter hver byte til binær
            List<string> binaryParts = new List<string>();
            foreach (byte b in bytes)
            {
                // Konverter byte til binær med 8 cifre
                string binary = Convert.ToString(b, 2).PadLeft(8, '0');
                binaryParts.Add(binary);
            }

            // Sammensæt resultatet med punktum som separator
            return string.Join(".", binaryParts);
        }

        /// <summary>
        /// Konverterer CIDR til subnetmaske i binær format
        /// </summary>
        /// <param name="cidr">CIDR værdien</param>
        /// <returns>Subnetmaske i binær format</returns>
        public static string ConvertCidrToBinaryMask(int cidr)
        {
            if (!IsValidCidr(cidr))
                return "Ugyldig CIDR";

            // Opret en 32-bit værdi med 1'ere i de første cidr positioner
            uint mask = 0xFFFFFFFF;
            mask = mask << (32 - cidr);

            // Konverter til bytes
            byte[] bytes = BitConverter.GetBytes(mask);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }

            // Konverter hver byte til binær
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
        /// </summary>
        /// <param name="cidr">CIDR værdien</param>
        /// <returns>Subnetmaske i decimal format</returns>
        public static string ConvertCidrToDecimalMask(int cidr)
        {
            if (!IsValidCidr(cidr))
                return "Ugyldig CIDR";

            // Opret en 32-bit værdi med 1'ere i de første cidr positioner
            uint mask = 0xFFFFFFFF;
            mask = mask << (32 - cidr);

            // Konverter til bytes
            byte[] bytes = BitConverter.GetBytes(mask);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }

            // Konverter til decimal format
            return string.Join(".", bytes);
        }

        /// <summary>
        /// Beregner netværksadresse
        /// </summary>
        /// <param name="ipAddress">IP-adressen</param>
        /// <param name="cidr">CIDR værdien</param>
        /// <returns>Netværksadressen</returns>
        public static string CalculateNetworkAddress(string ipAddress, int cidr)
        {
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

            // Beregn netværksadresse (IP AND Subnetmaske)
            byte[] networkBytes = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                networkBytes[i] = (byte)(ipBytes[i] & maskBytes[i]);
            }

            return new IPAddress(networkBytes).ToString();
        }

        /// <summary>
        /// Beregner broadcastadresse
        /// </summary>
        /// <param name="ipAddress">IP-adressen</param>
        /// <param name="cidr">CIDR værdien</param>
        /// <returns>Broadcastadressen</returns>
        public static string CalculateBroadcastAddress(string ipAddress, int cidr)
        {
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
            byte[] hostMaskBytes = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                hostMaskBytes[i] = (byte)(~maskBytes[i]);
            }

            // Beregn broadcastadresse (Netværksadresse OR Hostmaske)
            byte[] broadcastBytes = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                broadcastBytes[i] = (byte)((ipBytes[i] & maskBytes[i]) | hostMaskBytes[i]);
            }

            return new IPAddress(broadcastBytes).ToString();
        }

        /// <summary>
        /// Beregner antal hosts i subnet
        /// </summary>
        /// <param name="cidr">CIDR værdien</param>
        /// <returns>Antal hosts</returns>
        public static int CalculateHostCount(int cidr)
        {
            if (!IsValidCidr(cidr))
                return 0;

            // Antal host bits = 32 - cidr
            int hostBits = 32 - cidr;
            
            // Antal hosts = 2^hostBits - 2 (minus netværks- og broadcastadresse)
            // Men hvis cidr er 32, er der kun 1 host
            if (cidr == 32)
                return 1;
            else if (cidr == 31)
                return 2; // Special case for /31
            else
                return (int)Math.Pow(2, hostBits) - 2;
        }

        /// <summary>
        /// Hovedmetode til at beregne alle subnet informationer
        /// </summary>
        /// <param name="ipAddress">IP-adressen</param>
        /// <param name="cidr">CIDR værdien</param>
        /// <returns>SubnetResult med alle beregninger</returns>
        public static SubnetResult CalculateSubnet(string ipAddress, int cidr)
        {
            SubnetResult result = new SubnetResult();

            // Valider input
            if (!IsValidIpAddress(ipAddress) || !IsValidCidr(cidr))
            {
                result.NetworkAddress = "Ugyldig input";
                result.BroadcastAddress = "Ugyldig input";
                result.HostCount = 0;
                result.IpBinary = "Ugyldig input";
                result.SubnetMaskBinary = "Ugyldig input";
                result.SubnetMaskDecimal = "Ugyldig input";
                return result;
            }

            // Beregn alle værdier
            result.NetworkAddress = CalculateNetworkAddress(ipAddress, cidr);
            result.BroadcastAddress = CalculateBroadcastAddress(ipAddress, cidr);
            result.HostCount = CalculateHostCount(cidr);
            result.IpBinary = ConvertIpToBinary(ipAddress);
            result.SubnetMaskBinary = ConvertCidrToBinaryMask(cidr);
            result.SubnetMaskDecimal = ConvertCidrToDecimalMask(cidr);

            return result;
        }
    }
}
