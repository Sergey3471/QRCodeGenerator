using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;
using System.Windows.Media.Imaging;
using ZXing.Windows.Compatibility;
using WinForms = System.Windows.Forms;
using WpfApp = System.Windows;

namespace QRCodeGenerator
{
    public partial class MainWindow : WpfApp.Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private string excelFilePath = string.Empty;
        private string saveDirectory = string.Empty;
        private void GenerateQrCodes(string excelFilePath)
        {
            using (var workbook = new XLWorkbook(excelFilePath))
            {
                var worksheet = workbook.Worksheet(1); // Предполагаем, что контакты находятся на первом листе

                var contacts = new List<Contact>();
                foreach (var row in worksheet.RowsUsed().Skip(1)) // Пропускаем первую строку, предполагая, что это заголовки
                {
                    var firstName = row.Cell(1).GetString();
                    var lastName = row.Cell(2).GetString();
                    var phone = row.Cell(3).GetString();
                    var email = row.Cell(4).GetString();

                    contacts.Add(new Contact { FirstName = firstName, LastName = lastName, Phone = phone, Email = email });
                }

                foreach (var contact in contacts)
                {
                    var qrContent = $"MECARD:N:{contact.LastName},{contact.FirstName};TEL:{contact.Phone};EMAIL:{contact.Email};;";
                    var qrCode = GenerateQrCode(qrContent);
                    var fullPath = Path.Combine(saveDirectory, $"{contact.FirstName}_{contact.LastName}.png");
                    SaveQrCodeAsImage(qrCode, fullPath);
                }
            }
        }

        private WriteableBitmap GenerateQrCode(string content)
{
    var writer = new BarcodeWriter<WriteableBitmap>
    {
        Format = BarcodeFormat.QR_CODE,
        Options = new EncodingOptions
        {
            Height = 300,
            Width = 300,
            Margin = 1
        },
        Renderer = new WriteableBitmapRenderer()
    };

    return writer.Write(content);
}

        private void SaveQrCodeAsImage(WriteableBitmap qrCode, string fileName)
        {
            using (var fileStream = new FileStream(fileName, FileMode.Create))
            {
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(qrCode));
                encoder.Save(fileStream);
            }
        }


        private void ChooseExcelButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                Title = "Выберите Excel-файл с контактами"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                excelFilePath = openFileDialog.FileName;
                ExcelPathTextBox.Text = excelFilePath;
            }
        }

        private void ChooseFolderButton_Click(object sender, RoutedEventArgs e)
        {
            using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
            {
                dialog.Description = "Выберите папку для сохранения QR-кодов";
                var result = dialog.ShowDialog();

                if (result == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    saveDirectory = dialog.SelectedPath;
                    SavePathTextBox.Text = saveDirectory;
                }
            }
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(excelFilePath))
            {
                WpfApp.MessageBox.Show("Пожалуйста, выберите Excel-файл.");
                return;
            }

            if (string.IsNullOrWhiteSpace(saveDirectory))
            {
                System.Windows.MessageBox.Show("Пожалуйста, выберите папку для сохранения QR-кодов.");
                return;
            }

            GenerateQrCodes(excelFilePath);
        }
    }

    public class Contact
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Position {  get; set; }
    }
}