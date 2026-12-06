using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Image;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private MLContext _mlContext;
        private PredictionEngine<ImageInputData, ImagePrediction> _predictionEngine;

        // Masaüstündeki Dataset klasörünün yolu
        private readonly string _datasetFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Dataset");

        public Form1()
        {
            InitializeComponent();
            this.Shown += Form1_Shown;
            button1.Click += button1_Click;
        }

        private async void Form1_Shown(object sender, EventArgs e)
        {
            label1.Text = "Model eğitiliyor, lütfen bekleyin...";
            button1.Enabled = false;

            try
            {
                if (!Directory.Exists(_datasetFolder))
                {
                    MessageBox.Show($"Dataset klasörü bulunamadı:\n{_datasetFolder}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    label1.Text = "Hata: Dataset klasörü bulunamadı!";
                    return;
                }

                await Task.Run(() =>
                {
                    _mlContext = new MLContext(seed: 1);

                    // Klasör adlarını kategori etiketi (Label) olarak okuma
                    var imageFiles = Directory.GetFiles(_datasetFolder, "*.*", SearchOption.AllDirectories)
                        .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                    f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                                    f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                                    f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                        .Select(f => new ImageInputData
                        {
                            ImagePath = f,
                            Label = Directory.GetParent(f).Name
                        }).ToList();

                    if (imageFiles.Count < 4)
                        throw new Exception("Eğitim için en az 2 kategoride yeterli görüntü bulunamadı (En az 4 resim).");

                    IDataView fullData = _mlContext.Data.LoadFromEnumerable(imageFiles);
                    fullData = _mlContext.Data.ShuffleRows(fullData);

                    // Yerel görüntü işleme ve çok sınıflı sınıflandırma işlem hattı (Pipeline)
                    var pipeline = _mlContext.Transforms.Conversion.MapValueToKey(
                            outputColumnName: "LabelKey", inputColumnName: nameof(ImageInputData.Label))
                        .Append(_mlContext.Transforms.LoadImages(
                            outputColumnName: "ImageObject", imageFolder: _datasetFolder, inputColumnName: nameof(ImageInputData.ImagePath)))
                        .Append(_mlContext.Transforms.ResizeImages(
                            outputColumnName: "ResizedImage", imageWidth: 64, imageHeight: 64, inputColumnName: "ImageObject"))
                        .Append(_mlContext.Transforms.ExtractPixels(
                            outputColumnName: "Features", inputColumnName: "ResizedImage"))
                        .Append(_mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                            labelColumnName: "LabelKey", featureColumnName: "Features"))
                        .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                            outputColumnName: "PredictedLabel", inputColumnName: "PredictedLabel"));

                    // Modeli eğitme
                    ITransformer trainedModel = pipeline.Fit(fullData);
                    _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageInputData, ImagePrediction>(trainedModel);
                });

                label1.Text = "Model hazır! Tahmin için bir resim seçin.";
                button1.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Model eğitim hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                label1.Text = "Model eğitilemedi.";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_predictionEngine == null)
            {
                MessageBox.Show("Model henüz hazır değil!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Bir Görüntü Seçin";
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (!File.Exists(ofd.FileName))
                        {
                            MessageBox.Show("Seçilen dosya bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Seçilen resmi PictureBox'ta gösterme
                        pictureBox1.Image?.Dispose();
                        pictureBox1.Image = Image.FromFile(ofd.FileName);

                        // Tahmin yapma ve güven skorunu hesaplama
                        var sample = new ImageInputData { ImagePath = ofd.FileName };
                        var prediction = _predictionEngine.Predict(sample);

                        float maxScore = prediction.Score.Max() * 100f;
                        label1.Text = $"Tahmin: {prediction.PredictedLabel}\nGüven Skoru: %{maxScore:F2}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Görüntü işlenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }

    public class ImageInputData
    {
        public string ImagePath { get; set; }
        public string Label { get; set; }
    }

    public class ImagePrediction
    {
        public string PredictedLabel { get; set; }
        public float[] Score { get; set; }
    }
}