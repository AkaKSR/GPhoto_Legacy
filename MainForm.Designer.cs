using System.Drawing;
using System.Windows.Forms;

namespace GPhotoLegacy
{
    partial class MainForm
    {
        private TableLayoutPanel tableLayoutPanelMain;
        private DataGridView dataGridViewFiles;
        private TableLayoutPanel rightPanel;
        private PictureBox pictureBoxPreview;
        private RichTextBox richTextDescription;
        private FlowLayoutPanel flowButtonsLeft;
        private FlowLayoutPanel flowButtonsRight;
        private Button btnAdd;
        private Button btnOpen;
        private Button btnDelete;
        private Button btnPayloadDropdown;
        private ContextMenuStrip contextMenuPayload;
        private ToolStripMenuItem menuPayloadInject;
        private ToolStripMenuItem menuPayloadExtract;
        private Button btnBatch;
        private ContextMenuStrip contextMenuBatch;
        private ToolStripMenuItem menuBatchInject;
        private ToolStripMenuItem menuBatchExtract;
        private Button btnXmlFileDropdown;
        private ContextMenuStrip contextMenuFile;
        private ToolStripMenuItem menuFileLoad;
        private ToolStripMenuItem menuFileSave;
        private Button btnExit;
        // Custom dropdown button and menu
        // Removed btnFileDropDown and related custom menu

        private void InitializeComponent()
        {
            // Removed custom dropdown menu initialization

            this.contextMenuPayload = new ContextMenuStrip();
            this.menuPayloadInject = new ToolStripMenuItem();
            this.menuPayloadExtract = new ToolStripMenuItem();
            this.menuPayloadInject.Text = "주입";
            this.menuPayloadExtract.Text = "추출";
            this.contextMenuPayload.Items.AddRange(new ToolStripItem[] { this.menuPayloadInject, this.menuPayloadExtract });

            this.tableLayoutPanelMain = new TableLayoutPanel();
            this.dataGridViewFiles = new DataGridView();
            this.rightPanel = new TableLayoutPanel();
            this.pictureBoxPreview = new PictureBox();
            this.richTextDescription = new RichTextBox();
            this.flowButtonsLeft = new FlowLayoutPanel();
            this.flowButtonsRight = new FlowLayoutPanel();
            this.btnAdd = new Button();
            this.btnOpen = new Button();
            this.btnDelete = new Button();
            this.btnPayloadDropdown = new Button();
            this.btnBatch = new Button();
            this.contextMenuBatch = new ContextMenuStrip();
            this.menuBatchInject = new ToolStripMenuItem();
            this.menuBatchExtract = new ToolStripMenuItem();
            this.btnXmlFileDropdown = new Button();
            this.contextMenuFile = new ContextMenuStrip();
            this.menuFileLoad = new ToolStripMenuItem();
            this.menuFileSave = new ToolStripMenuItem();
            this.menuFileLoad.Text = "불러오기";
            this.menuFileSave.Text = "저장";
            this.contextMenuFile.Items.AddRange(new ToolStripItem[] { this.menuFileLoad, this.menuFileSave });
            this.btnExit = new Button();
            // Removed btnFileDropDown initialization

            // Main Form
            this.SuspendLayout();
            this.Text = "GPhoto Legacy";
            this.ClientSize = new Size(1000, 600);
            this.MinimumSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            // Set the form icon from embedded resources
            var icon = Properties.Resources.AppIcon;
            if (icon != null)
            {
                this.Icon = icon;
            }

            // tableLayoutPanelMain
            this.tableLayoutPanelMain.ColumnCount = 2;
            this.tableLayoutPanelMain.RowCount = 2;
            this.tableLayoutPanelMain.Dock = DockStyle.Fill;
            // Anchor 제거: TableLayoutPanel 내부에서는 Dock만 사용
            this.tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            this.tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            this.tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));

            // dataGridViewFiles
            this.dataGridViewFiles.Dock = DockStyle.Fill;
            // Anchor 제거: TableLayoutPanel 내부에서는 Dock만 사용
            this.dataGridViewFiles.AllowUserToAddRows = false;
            this.dataGridViewFiles.AllowUserToDeleteRows = false;
            this.dataGridViewFiles.RowHeadersVisible = false;
            this.dataGridViewFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewFiles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Allow users to resize column widths but prevent resizing of row heights
            this.dataGridViewFiles.AllowUserToResizeColumns = true;
            this.dataGridViewFiles.AllowUserToResizeRows = false;
            // Prevent header height/row header width resizing (keeps heights fixed)
            this.dataGridViewFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewFiles.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            // Add basic columns similar to the design
            // Selection checkbox column (left-most)
            this.dataGridViewFiles.Columns.Add(new DataGridViewCheckBoxColumn() { HeaderText = "", Name = "colSelect", FillWeight = 3, Width = 30, Resizable = DataGridViewTriState.False });
            this.dataGridViewFiles.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "No.", Name = "colNo", FillWeight = 3, Resizable = DataGridViewTriState.True });
            this.dataGridViewFiles.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "이미지 파일명", Name = "colFileName", FillWeight = 23, Resizable = DataGridViewTriState.True });
            // (file-select button column removed; per-cell embedded button is used instead)
            // Use checkbox columns for payload/upload flags so they display as checkboxes
            this.dataGridViewFiles.Columns.Add(new DataGridViewCheckBoxColumn() { HeaderText = "페이로드 유무", Name = "colPayload", FillWeight = 12, MinimumWidth = 160, Resizable = DataGridViewTriState.True });
            this.dataGridViewFiles.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "페이로드 파일명", Name = "colPayloadName", FillWeight = 24, Resizable = DataGridViewTriState.True });
            this.dataGridViewFiles.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "생성된 페이로드 파일명", Name = "colGeneratedPayloadName", FillWeight = 24, Resizable = DataGridViewTriState.True });
            this.dataGridViewFiles.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "설명", Name = "colDescription", FillWeight = 12, Resizable = DataGridViewTriState.True, Visible = false });

            // rightPanel
            this.rightPanel.ColumnCount = 1;
            this.rightPanel.RowCount = 2;
            this.rightPanel.Dock = DockStyle.Fill;
            // Anchor 제거: TableLayoutPanel 내부에서는 Dock만 사용
            this.rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            this.rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            // pictureBoxPreview
            this.pictureBoxPreview.Dock = DockStyle.Fill;
            // Anchor 제거: TableLayoutPanel 내부에서는 Dock만 사용
            this.pictureBoxPreview.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBoxPreview.SizeMode = PictureBoxSizeMode.Zoom;
            // Set initial default image from embedded resources
            var def = Properties.Resources.Default;
            if (def != null)
            {
                this.pictureBoxPreview.Image = new Bitmap(def);
                def.Dispose();
            }

            // Unified button size
            Size unifiedButtonSize = new Size(100, 40);

            // richTextDescription
            this.richTextDescription.Dock = DockStyle.Fill;
            // Anchor 제거: TableLayoutPanel 내부에서는 Dock만 사용
            this.richTextDescription.ReadOnly = false;

            // flowButtonsLeft
            this.flowButtonsLeft.FlowDirection = FlowDirection.LeftToRight;
            this.flowButtonsLeft.Dock = DockStyle.Fill;
            // Anchor 제거: TableLayoutPanel 내부에서는 Dock만 사용
            this.flowButtonsLeft.Padding = new Padding(10);
            this.flowButtonsLeft.WrapContents = false;
            this.flowButtonsLeft.AutoScroll = true;

            // flowButtonsRight
            this.flowButtonsRight.FlowDirection = FlowDirection.RightToLeft;
            this.flowButtonsRight.Dock = DockStyle.Fill;
            // Anchor 제거: TableLayoutPanel 내부에서는 Dock만 사용
            this.flowButtonsRight.Padding = new Padding(10);
            this.flowButtonsRight.WrapContents = false;

            // Buttons
            // File button (dropdown)
            this.btnXmlFileDropdown.Text = "XML ▾";
            this.btnXmlFileDropdown.Size = unifiedButtonSize;
            // Batch button (dropdown)
            this.btnBatch.Text = "배치 ▾";
            this.btnBatch.Size = unifiedButtonSize;
            // Removed custom dropdown button setup
            this.btnExit.Text = "종료";
            this.btnExit.Size = unifiedButtonSize;
            this.btnExit.Anchor = AnchorStyles.Right;
            this.btnExit.Click += (s, e) => this.Close();

            // Assemble left-bottom and right-bottom button panels inside a container
            var bottomPanel = new TableLayoutPanel();
            bottomPanel.ColumnCount = 2;
            bottomPanel.RowCount = 1;
            bottomPanel.Dock = DockStyle.Fill;
            // Anchor 제거: TableLayoutPanel 내부에서는 Dock만 사용
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            // Add/Delete/Open buttons to the left of the Load button
            this.btnAdd.Text = "추가";
            this.btnAdd.Size = unifiedButtonSize;
            this.btnOpen.Text = "열기";
            this.btnOpen.Size = unifiedButtonSize;
            this.btnOpen.Click += BtnOpen_Click;
            this.btnDelete.Text = "삭제";
            this.btnDelete.Size = unifiedButtonSize;
            this.btnPayloadDropdown.Text = "페이로드 ▾";
            this.btnPayloadDropdown.Size = unifiedButtonSize;

            this.flowButtonsLeft.Controls.Add(this.btnOpen);
            this.flowButtonsLeft.Controls.Add(this.btnAdd);
            this.flowButtonsLeft.Controls.Add(this.btnDelete);
            this.flowButtonsLeft.Controls.Add(this.btnPayloadDropdown);
            this.flowButtonsLeft.Controls.Add(this.btnXmlFileDropdown);
            this.flowButtonsLeft.Controls.Add(this.btnBatch);
            // Removed custom dropdown button from left flow panel

            this.flowButtonsRight.Controls.Add(this.btnExit);

            // Configure batch context menu
            this.menuBatchInject.Text = "주입";
            this.menuBatchExtract.Text = "추출";
            this.contextMenuBatch.Items.AddRange(new ToolStripItem[] { this.menuBatchInject, this.menuBatchExtract });

            bottomPanel.Controls.Add(this.flowButtonsLeft, 0, 0);
            bottomPanel.Controls.Add(this.flowButtonsRight, 1, 0);

            // Add controls to rightPanel
            this.rightPanel.Controls.Add(this.pictureBoxPreview, 0, 0);
            this.rightPanel.Controls.Add(this.richTextDescription, 0, 1);

            // Add main controls to tableLayoutPanelMain
            this.tableLayoutPanelMain.Controls.Add(this.dataGridViewFiles, 0, 0);
            this.tableLayoutPanelMain.SetRowSpan(this.dataGridViewFiles, 1);
            this.tableLayoutPanelMain.Controls.Add(this.rightPanel, 1, 0);
            this.tableLayoutPanelMain.Controls.Add(bottomPanel, 0, 1);
            // Make bottom panel span both columns so it lines up under both
            this.tableLayoutPanelMain.SetColumnSpan(bottomPanel, 2);

            // Add the main table to the form
            this.Controls.Add(this.tableLayoutPanelMain);
            // MainForm Anchor 제거

            this.ResumeLayout(false);
        }
        // 열기 버튼 클릭 이벤트
        private void BtnOpen_Click(object sender, System.EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "이미지/영상 파일 선택";
                dialog.Filter = "이미지/영상 파일|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff;*.webp;*.mp4;*.avi;*.mov;*.wmv;*.mkv|모든 파일|*.*";
                dialog.Multiselect = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (var filePath in dialog.FileNames)
                    {
                        var fileName = System.IO.Path.GetFileName(filePath);
                        bool isPayload = fileName.ToLower().Contains("_payload");
                        int rowIndex = this.dataGridViewFiles.Rows.Add();
                        var row = this.dataGridViewFiles.Rows[rowIndex];
                        row.Cells["colSelect"].Value = false;
                        row.Cells["colNo"].Value = (rowIndex + 1).ToString();
                        string fullPathAndName = filePath;
                        if (isPayload)
                        {
                            row.Cells["colPayload"].Value = true;
                            row.Cells["colGeneratedPayloadName"].Value = fullPathAndName;
                            row.Cells["colFileName"].Value = "";
                            // 미리보기: 이미지 파일만 표시
                            try
                            {
                                // 영상 파일 확장자 목록
                                string[] videoExts = { ".mp4", ".avi", ".mov", ".wmv", ".mkv" };
                                string ext = System.IO.Path.GetExtension(filePath).ToLower();
                                if (!videoExts.Contains(ext))
                                {
                                    this.pictureBoxPreview.Image = new Bitmap(filePath);
                                }
                                else
                                {
                                    this.pictureBoxPreview.Image = null; // 영상은 미리보기 없음
                                }
                            }
                            catch { this.pictureBoxPreview.Image = null; }
                        }
                        else
                        {
                            row.Cells["colPayload"].Value = false;
                            row.Cells["colFileName"].Value = fullPathAndName;
                            row.Cells["colGeneratedPayloadName"].Value = "";
                        }
                        // Optionally set other columns to blank
                        row.Cells["colPayloadName"].Value = "";
                        row.Cells["colDescription"].Value = "";
                    }
                }
            }
        }
    }
}
