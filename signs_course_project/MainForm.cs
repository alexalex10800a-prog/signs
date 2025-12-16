// MainForm.cs
using AForge.Video;
using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace signs_course_project
{
    public partial class MainForm : Form
    {
        private List<SignItem> signDictionary;
        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;
        private List<SignItem> currentLevelWords;
        private int currentWordIndex;
        private int correctAnswers;
        private int wrongAnswers;
        private Random random;

        // UI Controls
        private TabControl tabControl;
        private TabPage tabPageDictionary;
        private TabPage tabPageLevel1;
        private TabPage tabPageLevel2;
        private TabPage tabPageLevel3;
        private FlowLayoutPanel flowLayoutPanelDictionary;
        private PictureBox pictureBoxLevel1;
        private PictureBox pictureBoxLevel2;
        private PictureBox pictureBoxLevel3;
        private TextBox txtWord1, txtWord2, txtWord3;
        private Button btnStart1, btnStart2, btnStart3;
        private Button btnStop1, btnStop2, btnStop3;
        private Button btnNext1, btnNext2, btnNext3;

        private readonly Dictionary<int, int> levelWordCounts = new Dictionary<int, int>
        {
            { 1, 5 },
            { 2, 8 },
            { 3, 11 }
        };

        public MainForm()
        {
            BuildForm();
            InitializeDictionary();
            InitializeCamera();
            random = new Random();
            this.FormClosing += MainForm_FormClosing;
        }

        private void BuildForm()
        {
            // Main Form
            this.Size = new Size(520, 600);
            this.Text = "Обучения языку жестов";
            this.FormClosing += MainForm_FormClosing;

            // Create TabControl
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Location = new Point(0, 0)
            };

            // Create Tab Pages
            tabPageDictionary = new TabPage("Словарик");
            tabPageLevel1 = new TabPage("Уровень 1");
            tabPageLevel2 = new TabPage("Уровень 2");
            tabPageLevel3 = new TabPage("Уровень 3");

            // Add tabs to tab control
            tabControl.TabPages.AddRange(new TabPage[] {
                tabPageDictionary, tabPageLevel1, tabPageLevel2, tabPageLevel3
            });

            // Initialize Dictionary Tab
            InitializeDictionaryTab();

            // Initialize Level Tabs
            InitializeLevelTab(tabPageLevel1, 1);
            InitializeLevelTab(tabPageLevel2, 2);
            InitializeLevelTab(tabPageLevel3, 3);

            this.Controls.Add(tabControl);
        }

        private void InitializeDictionaryTab()
        {
            flowLayoutPanelDictionary = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10)
            };
            tabPageDictionary.Controls.Add(flowLayoutPanelDictionary);
        }

        private void InitializeLevelTab(TabPage tabPage, int level)
        {
            // PictureBox for webcam
            PictureBox pictureBox = new PictureBox
            {
                Size = new Size(400, 300),
                Location = new Point(20, 20),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            // TextBox for word display
            TextBox textBox = new TextBox
            {
                Size = new Size(200, 25),
                Location = new Point(20, 340),
                ReadOnly = true,
                Font = new Font("Arial", 12),
                TextAlign = HorizontalAlignment.Center
            };

            // Buttons
            Button startBtn = new Button
            {
                Text = "Старт",
                Size = new Size(75, 30),
                Location = new Point(20, 380),
                Tag = level
            };

            Button stopBtn = new Button
            {
                Text = "Стоп",
                Size = new Size(75, 30),
                Location = new Point(105, 380),
                Tag = level,
                Enabled = false
            };

            Button nextBtn = new Button
            {
                Text = "Далее",
                Size = new Size(75, 30),
                Location = new Point(190, 380),
                Tag = level,
                Enabled = false
            };

            // Wire up events
            startBtn.Click += StartButton_Click;
            stopBtn.Click += StopButton_Click;
            nextBtn.Click += NextButton_Click;

            // Add controls to tab page
            tabPage.Controls.AddRange(new Control[] {
                pictureBox, textBox, startBtn, stopBtn, nextBtn
            });

            // Store references based on level
            switch (level)
            {
                case 1:
                    pictureBoxLevel1 = pictureBox;
                    txtWord1 = textBox;
                    btnStart1 = startBtn;
                    btnStop1 = stopBtn;
                    btnNext1 = nextBtn;
                    break;
                case 2:
                    pictureBoxLevel2 = pictureBox;
                    txtWord2 = textBox;
                    btnStart2 = startBtn;
                    btnStop2 = stopBtn;
                    btnNext2 = nextBtn;
                    break;
                case 3:
                    pictureBoxLevel3 = pictureBox;
                    txtWord3 = textBox;
                    btnStart3 = startBtn;
                    btnStop3 = stopBtn;
                    btnNext3 = nextBtn;
                    break;
            }
        }

        // Event handlers for buttons
        private void StartButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is int level)
            {
                StartLevel(level);
            }
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is int level)
            {
                StopLevel(level);
            }
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is int level)
            {
                NextWord(level);
            }
        }

        private void InitializeDictionary()
        {
            signDictionary = new List<SignItem>();
            AddDemoSigns();
            PopulateDictionaryTab();
        }

        private void AddDemoSigns()
        {
            string[] words = { "Здравствуйте", "Спасибо", "Пожалуйста", "Да", "Нет", "Помогите",
                              "Вода", "Еда", "Дом", "Семья", "Любовь", "Друг" };

            foreach (string word in words)
            {
                // Create placeholder images
                Bitmap smallImage = CreatePlaceholderImage(64, 64, word, Color.LightBlue);
                Bitmap largeImage = CreatePlaceholderImage(200, 200, word, Color.LightGreen);

                signDictionary.Add(new SignItem(
                    word,
                    $"Это жест для слова: '{word}'. Описание: ",
                    smallImage,
                    largeImage
                ));
            }
        }

        private Bitmap CreatePlaceholderImage(int width, int height, string text, Color color)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(color);
                using (Font font = new Font("Arial", 8))
                using (StringFormat sf = new StringFormat()
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    g.DrawString(text, font, Brushes.Black,
                               new RectangleF(0, 0, width, height), sf);
                }
            }
            return bmp;
        }

        private void PopulateDictionaryTab()
        {
            flowLayoutPanelDictionary.Controls.Clear();

            foreach (var sign in signDictionary)
            {
                var signPanel = CreateSignPanel(sign);
                flowLayoutPanelDictionary.Controls.Add(signPanel);
            }
        }

        private Panel CreateSignPanel(SignItem sign)
        {
            Panel panel = new Panel
            {
                Size = new Size(100, 120),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5),
                Cursor = Cursors.Hand
            };

            PictureBox pb = new PictureBox
            {
                Image = sign.SmallImage,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(80, 80),
                Location = new Point(10, 10),
                Tag = sign
            };
            pb.Click += SignPictureBox_Click;

            Label label = new Label
            {
                Text = sign.Word,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(80, 20),
                Location = new Point(10, 90)
            };

            panel.Controls.Add(pb);
            panel.Controls.Add(label);

            return panel;
        }

        private void SignPictureBox_Click(object sender, EventArgs e)
        {
            var pictureBox = sender as PictureBox;
            if (pictureBox?.Tag is SignItem sign)
            {
                ShowSignDetail(sign);
            }
        }

        private void ShowSignDetail(SignItem sign)
        {
            Form detailForm = new Form
            {
                Text = $"Жест для слова: {sign.Word}",
                Size = new Size(400, 500),
                StartPosition = FormStartPosition.CenterParent
            };

            PictureBox largePb = new PictureBox
            {
                Image = sign.LargeImage,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(300, 300),
                Location = new Point(50, 20)
            };

            TextBox descriptionBox = new TextBox
            {
                Text = sign.Description,
                Multiline = true,
                ReadOnly = true,
                Size = new Size(300, 100),
                Location = new Point(50, 340),
                ScrollBars = ScrollBars.Vertical
            };

            Button closeBtn = new Button
            {
                Text = "Закрыть",
                Size = new Size(75, 30),
                Location = new Point(162, 450)
            };
            closeBtn.Click += (s, e) => detailForm.Close();

            detailForm.Controls.AddRange(new Control[] { largePb, descriptionBox, closeBtn });
            detailForm.ShowDialog();
        }

        private void InitializeCamera()
        {
            try
            {
                videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

                if (videoDevices.Count == 0)
                {
                    MessageBox.Show("No cameras found!");
                    return;
                }

                // Show available cameras in debug message
                string cameraList = "Available cameras:\n";
                for (int i = 0; i < videoDevices.Count; i++)
                {
                    cameraList += $"{i}: {videoDevices[i].Name}\n";
                }
                MessageBox.Show(cameraList, "Camera Debug Info");

                // Try to find a non-OBS camera
                VideoCaptureDevice selectedCamera = null;
                string selectedCameraName = "";

                for (int i = 0; i < videoDevices.Count; i++)
                {
                    string cameraName = videoDevices[i].Name;

                    // Skip OBS virtual camera
                    if (cameraName.Contains("OBS") || cameraName.Contains("Virtual") || cameraName.Contains("obs"))
                    {
                        continue;
                    }

                    // Use the first non-OBS camera found
                    selectedCamera = new VideoCaptureDevice(videoDevices[i].MonikerString);
                    selectedCameraName = cameraName;
                    break;
                }

                // If no non-OBS camera found, use the first one
                if (selectedCamera == null && videoDevices.Count > 0)
                {
                    selectedCamera = new VideoCaptureDevice(videoDevices[0].MonikerString);
                    selectedCameraName = videoDevices[0].Name;
                }

                if (selectedCamera != null)
                {
                    videoSource = selectedCamera;
                    videoSource.NewFrame += VideoSource_NewFrame;

                    MessageBox.Show($"Using camera: {selectedCameraName}", "Camera Selected");

                    // Start camera immediately to test
                    videoSource.Start();
                }
                else
                {
                    MessageBox.Show("No usable cameras found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing camera: {ex.Message}\n\nStack Trace: {ex.StackTrace}", "Camera Error");
            }
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                if (eventArgs?.Frame == null)
                    return;

                var bitmap = (Bitmap)eventArgs.Frame.Clone();

                // Используем Invoke для безопасного доступа к UI
                if (tabControl.InvokeRequired)
                {
                    tabControl.Invoke(new Action<Bitmap>(UpdateCameraUI), bitmap);
                }
                else
                {
                    UpdateCameraUI(bitmap);
                }
            }
            catch (Exception ex)
            {
                // Можно добавить логирование ошибок
                // Debug.WriteLine($"Error in NewFrame: {ex.Message}");
            }
        }

        // Новый метод для обновления UI в главном потоке
        private void UpdateCameraUI(Bitmap bitmap)
        {
            try
            {
                if (tabControl.SelectedTab == tabPageLevel1 && pictureBoxLevel1 != null && !pictureBoxLevel1.IsDisposed)
                {
                    UpdatePictureBox(pictureBoxLevel1, bitmap);
                }
                else if (tabControl.SelectedTab == tabPageLevel2 && pictureBoxLevel2 != null && !pictureBoxLevel2.IsDisposed)
                {
                    UpdatePictureBox(pictureBoxLevel2, bitmap);
                }
                else if (tabControl.SelectedTab == tabPageLevel3 && pictureBoxLevel3 != null && !pictureBoxLevel3.IsDisposed)
                {
                    UpdatePictureBox(pictureBoxLevel3, bitmap);
                }
                else
                {
                    // Если не нашли подходящий PictureBox, освобождаем bitmap
                    bitmap.Dispose();
                }
            }
            catch (Exception ex)
            {
                // Освобождаем bitmap в случае ошибки
                bitmap?.Dispose();
                // Debug.WriteLine($"Error updating UI: {ex.Message}");
            }
        }

        private void UpdatePictureBox(PictureBox pictureBox, Bitmap bitmap)
        {
            if (pictureBox.InvokeRequired)
            {
                pictureBox.Invoke(new Action<PictureBox, Bitmap>(UpdatePictureBox), pictureBox, bitmap);
            }
            else
            {
                if (pictureBox.Image != null)
                {
                    pictureBox.Image.Dispose();
                }
                pictureBox.Image = bitmap;
            }
        }

        private void StartLevel(int level)
        {
            try
            {
                if (videoSource != null && !videoSource.IsRunning)
                {
                    videoSource.Start();
                }

                // Get random words for the level
                currentLevelWords = GetRandomWords(levelWordCounts[level]);
                currentWordIndex = 0;
                correctAnswers = 0;
                wrongAnswers = 0;

                UpdateLevelUI(level, true);
                ShowCurrentWord(level);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting level: {ex.Message}");
            }
        }

        private List<SignItem> GetRandomWords(int count)
        {
            return signDictionary.OrderBy(x => random.Next()).Take(count).ToList();
        }

        private void UpdateLevelUI(int level, bool isStarting)
        {
            Button startBtn = GetStartButton(level);
            Button stopBtn = GetStopButton(level);
            Button nextBtn = GetNextButton(level);
            TextBox textBox = GetTextBox(level);

            if (startBtn != null) startBtn.Enabled = !isStarting;
            if (stopBtn != null) stopBtn.Enabled = isStarting;
            if (nextBtn != null) nextBtn.Enabled = isStarting;
            if (textBox != null && isStarting)
                textBox.BackColor = SystemColors.Window;
        }

        private void ShowCurrentWord(int level)
        {
            if (currentWordIndex < currentLevelWords.Count)
            {
                var currentWord = currentLevelWords[currentWordIndex];
                var textBox = GetTextBox(level);
                if (textBox != null)
                {
                    textBox.Text = currentWord.Word;
                }

                // Simulate recognition for demo
                SimulateRecognition(level);
            }
            else
            {
                ShowResults(level);
            }
        }

        private void SimulateRecognition(int level)
        {
            System.Windows.Forms.Timer recognitionTimer = new System.Windows.Forms.Timer();
            recognitionTimer.Interval = 2000;
            recognitionTimer.Tick += (s, e) =>
            {
                recognitionTimer.Stop();
                recognitionTimer.Dispose();

                bool isCorrect = random.Next(2) == 0;
                ProcessRecognitionResult(level, isCorrect);
            };
            recognitionTimer.Start();
        }

        private void ProcessRecognitionResult(int level, bool isCorrect)
        {
            var textBox = GetTextBox(level);
            if (textBox != null)
            {
                textBox.BackColor = isCorrect ? Color.LightGreen : Color.LightCoral;

                if (isCorrect)
                    correctAnswers++;
                else
                    wrongAnswers++;
            }
        }

        private void StopLevel(int level)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
            }
            UpdateLevelUI(level, false);
            ResetTextBox(level);
        }

        private void NextWord(int level)
        {
            var textBox = GetTextBox(level);
            if (textBox != null)
            {
                textBox.BackColor = SystemColors.Window; // Reset to default white
            }

            currentWordIndex++;
            ShowCurrentWord(level);
        }

        private void ShowResults(int level)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
            }

            var wrongWords = currentLevelWords
                .Where((word, index) => index < currentWordIndex)
                .Select(word => word.Word)
                .ToList();

            using (ResultsForm resultsForm = new ResultsForm(correctAnswers, wrongAnswers, wrongWords))
            {
                resultsForm.ShowDialog();
            }

            UpdateLevelUI(level, false);
            ResetTextBox(level);
        }

        private void ResetTextBox(int level)
        {
            var textBox = GetTextBox(level);
            if (textBox != null)
            {
                textBox.Text = "";
                textBox.BackColor = SystemColors.Window;
            }
        }

        // Helper methods to get controls for each level
        private Button GetStartButton(int level)
        {
            switch (level)
            {
                case 1: return btnStart1;
                case 2: return btnStart2;
                case 3: return btnStart3;
                default: return null;
            }
        }

        private Button GetStopButton(int level)
        {
            switch (level)
            {
                case 1: return btnStop1;
                case 2: return btnStop2;
                case 3: return btnStop3;
                default: return null;
            }
        }

        private Button GetNextButton(int level)
        {
            switch (level)
            {
                case 1: return btnNext1;
                case 2: return btnNext2;
                case 3: return btnNext3;
                default: return null;
            }
        }

        private TextBox GetTextBox(int level)
        {
            switch (level)
            {
                case 1: return txtWord1;
                case 2: return txtWord2;
                case 3: return txtWord3;
                default: return null;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoSource != null)
            {
                if (videoSource.IsRunning)
                {
                    videoSource.SignalToStop();
                    videoSource.WaitForStop();
                }
                videoSource.NewFrame -= VideoSource_NewFrame;
            }

            // Очистка изображений
            foreach (var sign in signDictionary)
            {
                sign.SmallImage?.Dispose();
                sign.LargeImage?.Dispose();
            }
        }
    }
}