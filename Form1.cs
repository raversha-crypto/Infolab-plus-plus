using System.Runtime.InteropServices;
using System;
using System.Management;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Infolab
{
    public partial class Form1 : Form

    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Очищаем все поля
            rtbMB.Clear(); rtbCPU.Clear(); rtbGPU.Clear();
            rtbRAM.Clear(); rtbDisk.Clear(); rtbOS.Clear(); rtbDisplay.Clear();

            try
            {
                // 1. МАТЕРИНСКАЯ ПЛАТА
                var mbSearch = new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard");
                foreach (ManagementObject obj in mbSearch.Get())
                {
                    rtbMB.AppendText($"Manufacturer: {obj["Manufacturer"]}\n");
                    rtbMB.AppendText($"Model: {obj["Product"]}\n");
                    rtbMB.AppendText($"OEM: {obj["Version"]}\n");
                }

                // 2. ПРОЦЕССОР
                var cpuSearch = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
                foreach (ManagementObject obj in cpuSearch.Get())
                {
                    rtbCPU.AppendText($"Manufacturer: {obj["Manufacturer"]}\n");
                    rtbCPU.AppendText($"Name: {obj["Name"]}\n");
                }

                // 3. ВИДЕОКАРТА
                var gpuSearch = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
                foreach (ManagementObject obj in gpuSearch.Get())
                {
                    rtbGPU.AppendText($"Model: {obj["Name"]}\n");

                    // ВСТАВЛЯЕМ СЮДА ВМЕСТО СТАРОЙ СТРОКИ С ДАТОЙ:
                    string rawDate = obj["DriverDate"]?.ToString();
                    if (rawDate != null && rawDate.Length >= 8)
                    {
                        string year = rawDate.Substring(0, 4);
                        string month = rawDate.Substring(4, 2);
                        string day = rawDate.Substring(6, 2);
                        rtbGPU.AppendText($"Driver date: {day}.{month}.{year}\n\n");
                    }
                }

                // 4. ОПЕРАТИВНАЯ ПАМЯТЬ
                rtbRAM.Clear();
                var ramSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMemory");
                long totalRamBytes = 0; // Переменная для суммы всех байт
                int slotCount = 0;

                foreach (ManagementObject obj in ramSearcher.Get())
                {
                    slotCount++;
                    long capacityBytes = Convert.ToInt64(obj["Capacity"]);
                    totalRamBytes += capacityBytes; // Плюсуем к общей сумме
                    rtbRAM.AppendText($"RAM frequency: {obj["Speed"]} MHz\n\n");

                    // Выводим инфу по конкретному слоту
                    long slotGB = capacityBytes / 1024 / 1024 / 1024;
                    rtbRAM.AppendText($"Slot {slotCount}: {slotGB} GB\n");
                }

                // В конце, после цикла, выводим общую сумму
                long totalGB = totalRamBytes / 1024 / 1024 / 1024;
                rtbRAM.AppendText("\n---------------------------\n");
                rtbRAM.AppendText($"TOTAL RAM: {totalGB} GB");


                // 5. НАКОПИТЕЛИ
                var diskSearch = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
                foreach (ManagementObject obj in diskSearch.Get())
                {
                    long size = Convert.ToInt64(obj["Size"]) / 1024 / 1024 / 1024;
                    rtbDisk.AppendText($"Disk: {obj["Model"]}\n\r\nСapacity: {size} GB\n\n");
                }

                // 6. ОС
                var osSearch = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
                foreach (ManagementObject obj in osSearch.Get())
                {
                    rtbOS.AppendText($"OS: {obj["Caption"]}\nVersion: {obj["Version"]}");
                }

                // 7. ДИСПЛЕЙ
                rtbDisplay.AppendText($"Screen resolution: {Screen.PrimaryScreen?.Bounds.Width}x{Screen.PrimaryScreen?.Bounds.Height}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void rtbGPU_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAbout_Click(object sender, EventArgs e)
        {// 1. Создаем экземпляр окна "О программе"
            FormAbout aboutWindow = new FormAbout();

            // 2. Показываем его ПОВЕРХ основного окна
            aboutWindow.ShowDialog();


        }

        private void rtbMB_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
