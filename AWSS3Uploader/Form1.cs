using System;
using System.IO;
using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;

namespace AWSS3Uploader
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbRegion.Items.AddRange(new string[]
            {
                    "us-east-1",   // US East (N. Virginia)
                    "us-west-1",   // US West (N. California)
                    "us-west-2",   // US West (Oregon)
                    "eu-west-1",   // EU (Ireland)
                    "eu-central-1" // EU (Frankfurt)
                                   // Add more regions as needed
            });

            // Optionally, set a default selected index
            cmbRegion.SelectedIndex = 0;
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = "c:\\";
                openFileDialog.Filter = "All files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Get the path of specified file
                    txtFilePath.Text = openFileDialog.FileName;
                }
            }
        }

        private async void btnUplaod_Click(object sender, EventArgs e)
        {
            string accessKeyId = textAccessKeyId.Text;
            string secretAccessKey = textAccessKey.Text;
            string? selectedRegion = cmbRegion.SelectedItem?.ToString();
            string bucketName = txtBucketName.Text;
            string filePath = txtFilePath.Text;

            if (string.IsNullOrWhiteSpace(accessKeyId) ||
                string.IsNullOrWhiteSpace(secretAccessKey) ||
                string.IsNullOrWhiteSpace(selectedRegion) ||
                string.IsNullOrWhiteSpace(bucketName) ||
                string.IsNullOrWhiteSpace(filePath))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                RegionEndpoint bucketRegion = RegionEndpoint.GetBySystemName(selectedRegion);
                using var s3Client = new AmazonS3Client(accessKeyId, secretAccessKey, bucketRegion);
                var fileTransferUtility = new TransferUtility(s3Client);

                await fileTransferUtility.UploadAsync(filePath, bucketName);
                MessageBox.Show("File upload completed.");
            }
            catch (AmazonS3Exception ex)
            {
                MessageBox.Show($"Error encountered: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unknown error occurred: {ex.Message}");
            }
        }
    }
}
