
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week3_Prototype;

public class MainForm : Form
{
    private Label lblName;
    private TextBox txtName;
    private Button btnAdd;
    private Button btnRemove;
    private ListBox lstQueue;
    private Label lblStatus;

    public MainForm()
    {
        Name = "frmQueueManager";
        Text = "Student Queue Manager";
        Size = new Size(600, 500);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(500, 400);

        lblName = new Label
        {
            Name = "lblName",
            Text = "Student Name:",
            Location = new Point(30, 30),
            AutoSize = true
        };

        txtName = new TextBox
        {
            Name = "txtName",
            Location = new Point(30, 55),
            Size = new Size(510, 30),
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            TabIndex = 0
        };

        btnAdd = new Button
        {
            Name = "btnAdd",
            Text = "Add Student",
            Location = new Point(30, 100),
            Size = new Size(150, 40),
            TabIndex = 1
        };

        lstQueue = new ListBox
        {
            Name = "lstQueue",
            Location = new Point(30, 165),
            Size = new Size(510, 190),
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Bottom |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            TabIndex = 2
        };

        btnRemove = new Button
        {
            Name = "btnRemove",
            Text = "Remove Selected",
            Location = new Point(30, 370),
            Size = new Size(180, 40),
            Anchor = AnchorStyles.Bottom |
                     AnchorStyles.Left,
            TabIndex = 3
        };

        lblStatus = new Label
        {
            Name = "lblStatus",
            Text = "Ready. Waiting for input.",
            Location = new Point(30, 430),
            AutoSize = true,
            Anchor = AnchorStyles.Bottom |
                     AnchorStyles.Left
        };
        btnAdd.Click += btnAdd_Click;
        btnRemove.Click += btnRemove_Click;

        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(btnAdd);
        Controls.Add(lstQueue);
        Controls.Add(btnRemove);
        Controls.Add(lblStatus);

        AcceptButton = btnAdd;
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        string studentName = txtName.Text.Trim();

        if (string.IsNullOrWhiteSpace(studentName))
        {
            lblStatus.Text = "Error: Student name cannot be empty.";

            MessageBox.Show(
                "Please enter a student name.",
                "Invalid Input",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            txtName.Focus();
            return;
        }

        lstQueue.Items.Add(studentName);

        txtName.Clear();
        txtName.Focus();

        lblStatus.Text =
            studentName + " was successfully added.";
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedIndex == -1)
        {
            lblStatus.Text = "Please select a student first.";

            MessageBox.Show(
                "Please select a student to remove.",
                "No Selection",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            return;
        }

        string studentName =
            lstQueue.SelectedItem?.ToString() ?? "";

        DialogResult result = MessageBox.Show(
            "Are you sure you want to remove " +
            studentName + "?",
            "Confirm Removal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (result != DialogResult.Yes)
        {
            lblStatus.Text = "Removal cancelled.";

            return;
        }

        lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);

        lblStatus.Text =
            studentName + " was successfully removed.";
    }
}

