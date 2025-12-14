using System.Diagnostics;
using System.Windows.Forms;

namespace QuickSortApp
{
    public partial class MainForm : Form
    {
        // UI Controls
        private NumericUpDown nudSize = null!;
        private Button btnSort;
        private ListBox lbOriginal;
        private ListBox lbSorted;
        private Label lblStats;
        private Label lblOriginalTitle;
        private Label lblSortedTitle;
        
        public MainForm()
        {
            InitializeComponent();

        }

        private void InitializeComponent()
        {
            topPanel = new Panel();
            cmbMetodos = new ComboBox();
            lblSize = new Label();
            nudSize = new NumericUpDown();
            btnSort = new Button();
            bottomPanel = new Panel();
            lblStats = new Label();
            splitContainer = new SplitContainer();
            leftPanel = new Panel();
            lbOriginal = new ListBox();
            lblOriginalTitle = new Label();
            rightPanel = new Panel();
            lbSorted = new ListBox();
            lblSortedTitle = new Label();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).BeginInit();
            bottomPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.WhiteSmoke;
            topPanel.Controls.Add(cmbMetodos);
            topPanel.Controls.Add(lblSize);
            topPanel.Controls.Add(nudSize);
            topPanel.Controls.Add(btnSort);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Padding = new Padding(20);
            topPanel.Size = new Size(782, 80);
            topPanel.TabIndex = 2;
            // 
            // cmbMetodos
            // 
            cmbMetodos.FormattingEnabled = true;
            cmbMetodos.Location = new Point(387, 31);
            cmbMetodos.Name = "cmbMetodos";
            cmbMetodos.Size = new Size(220, 25);
            cmbMetodos.TabIndex = 3;
            cmbMetodos.SelectedIndexChanged += cmbMetodos_SelectedIndexChanged;
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(20, 30);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(72, 19);
            lblSize.TabIndex = 0;
            lblSize.Text = "Array Size:";
            // 
            // nudSize
            // 
            nudSize.Location = new Point(115, 25);
            nudSize.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudSize.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudSize.Name = "nudSize";
            nudSize.Size = new Size(100, 25);
            nudSize.TabIndex = 1;
            nudSize.Value = new decimal(new int[] { 100, 0, 0, 0 });
            nudSize.ValueChanged += nudSize_ValueChanged;
            // 
            // btnSort
            // 
            btnSort.BackColor = Color.DodgerBlue;
            btnSort.FlatStyle = FlatStyle.Flat;
            btnSort.ForeColor = Color.White;
            btnSort.Location = new Point(231, 25);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(150, 35);
            btnSort.TabIndex = 2;
            btnSort.Text = "Generate & Sort";
            btnSort.UseVisualStyleBackColor = false;
            btnSort.Click += BtnSort_Click;
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = Color.LightYellow;
            bottomPanel.Controls.Add(lblStats);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 417);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Padding = new Padding(10);
            bottomPanel.Size = new Size(782, 257);
            bottomPanel.TabIndex = 1;
            // 
            // lblStats
            // 
            lblStats.Dock = DockStyle.Fill;
            lblStats.Font = new Font("Consolas", 11F, FontStyle.Bold);
            lblStats.Location = new Point(10, 10);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(762, 237);
            lblStats.TabIndex = 0;
            lblStats.Text = "Statistics will appear here...";
            lblStats.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 80);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(leftPanel);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(rightPanel);
            splitContainer.Size = new Size(782, 337);
            splitContainer.SplitterDistance = 484;
            splitContainer.TabIndex = 0;
            // 
            // leftPanel
            // 
            leftPanel.Controls.Add(lbOriginal);
            leftPanel.Controls.Add(lblOriginalTitle);
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(10);
            leftPanel.Size = new Size(484, 337);
            leftPanel.TabIndex = 0;
            // 
            // lbOriginal
            // 
            lbOriginal.Dock = DockStyle.Fill;
            lbOriginal.ItemHeight = 17;
            lbOriginal.Location = new Point(10, 40);
            lbOriginal.Name = "lbOriginal";
            lbOriginal.Size = new Size(464, 287);
            lbOriginal.TabIndex = 0;
            lbOriginal.SelectedIndexChanged += lbOriginal_SelectedIndexChanged;
            // 
            // lblOriginalTitle
            // 
            lblOriginalTitle.Dock = DockStyle.Top;
            lblOriginalTitle.Location = new Point(10, 10);
            lblOriginalTitle.Name = "lblOriginalTitle";
            lblOriginalTitle.Size = new Size(464, 30);
            lblOriginalTitle.TabIndex = 1;
            lblOriginalTitle.Text = "Original Array (Random 0-100)";
            lblOriginalTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(lbSorted);
            rightPanel.Controls.Add(lblSortedTitle);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(0, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(10);
            rightPanel.Size = new Size(294, 337);
            rightPanel.TabIndex = 0;
            // 
            // lbSorted
            // 
            lbSorted.Dock = DockStyle.Fill;
            lbSorted.ItemHeight = 17;
            lbSorted.Location = new Point(10, 40);
            lbSorted.Name = "lbSorted";
            lbSorted.Size = new Size(274, 287);
            lbSorted.TabIndex = 0;
            // 
            // lblSortedTitle
            // 
            lblSortedTitle.Dock = DockStyle.Top;
            lblSortedTitle.Location = new Point(10, 10);
            lblSortedTitle.Name = "lblSortedTitle";
            lblSortedTitle.Size = new Size(274, 30);
            lblSortedTitle.TabIndex = 1;
            lblSortedTitle.Text = "Sorted Array ";
            lblSortedTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            ClientSize = new Size(782, 674);
            Controls.Add(splitContainer);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);
            Font = new Font("Segoe UI", 10F);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Algorithm Tester - .NET Core 8";
            Load += MainForm_Load;
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).EndInit();
            bottomPanel.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            rightPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void BtnSort_Click(object sender, EventArgs e)
        {

            // 1. Preparación
            int size = (int)nudSize.Value;
            int[] numbers = GenerateRandomArray(size);

            lbOriginal.Items.Clear();
            lbSorted.Items.Clear();
            lblStats.Text = "Processing...";

            int displayLimit = 1000;

            // 2. Mostrar arreglo original
            lbOriginal.BeginUpdate();
            for (int i = 0; i < Math.Min(size, displayLimit); i++)
            {
                lbOriginal.Items.Add($"[{i}]: {numbers[i]}");
            }
            if (size > displayLimit)
                lbOriginal.Items.Add($"... {size - displayLimit} more items hidden ...");
            lbOriginal.EndUpdate();

            // 3. Reset estadísticas
            Order.SwapCount = 0;
            Order.ComparisonCount = 0;

            // 4. Ejecutar método seleccionado
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            // LLAMAR AL MÉTODO CORRECTO
            switch (cmbMetodos.SelectedItem.ToString())
            {
                case "Gnome Sort":
                    Order.GnomeSort(numbers);
                    break;

                case "Insertion Sort":
                    Order.InsertSort(numbers);
                    break;

                case "Bubble Sort":
                    Order.BubbleSort(numbers);
                    break;

                case "Cocktail Sort":
                    Order.CocktailSort(numbers);
                    break;

                case "Shell Sort":
                    Order.ShellSort(numbers);
                    break;

                case "Heap Sort":
                    Order.HeapSort(numbers);
                    break;

                case "Counting Sort":
                    Order.CountingSort(numbers);
                    break;

                case "Radix Sort":
                    Order.RadixSort(numbers);
                    break;

                case "Natural Merge Sort":
                    List<int> lista = numbers.ToList();
                    Order.SortNatural(lista);
                    numbers = lista.ToArray();
                    break;
            }

            stopwatch.Stop();

            // 5. Mostrar arreglo ordenado
            lbSorted.BeginUpdate();
            for (int i = 0; i < Math.Min(size, displayLimit); i++)
            {
                lbSorted.Items.Add($"[{i}]: {numbers[i]}");
            }
            if (size > displayLimit)
                lbSorted.Items.Add($"... {size - displayLimit} more items hidden ...");
            lbSorted.EndUpdate();

            // 6. Mostrar estadísticas
            lblStats.Text =
                $"Time Elapsed: {stopwatch.Elapsed.TotalMilliseconds:F4} ms\n" +
                $"Total Swaps: {Order.SwapCount:N0}\n" +
                $"Comparisons: {Order.ComparisonCount:N0}\n" +
                $"Array Size: {size}";

        }

        /// <summary>
        /// Generates an array of random integers between 0 and 100.
        /// </summary>
        /// <param name="size">Size of the array.</param>
        /// <returns>Int array.</returns>
        private int[] GenerateRandomArray(int size)
        {
            Random rnd = new Random();
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                // Random between 0 and 100 (inclusive 100 requires 101 as upper bound)
                arr[i] = rnd.Next(0, 101);
            }
            return arr;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cmbMetodos.Items.Add("Gnome Sort");
            cmbMetodos.Items.Add("Insertion Sort");
            cmbMetodos.Items.Add("Bubble Sort");
            cmbMetodos.Items.Add("Cocktail Sort");
            cmbMetodos.Items.Add("Shell Sort");
            cmbMetodos.Items.Add("Heap Sort");
            cmbMetodos.Items.Add("Natural Merge Sort");
            cmbMetodos.Items.Add("Counting Sort");
            cmbMetodos.Items.Add("Radix Sort");

            cmbMetodos.SelectedIndex = 0; // seleccionar uno por defecto
        }

        private void cmbMetodos_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

      
        private void lbOriginal_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void nudSize_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
