using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace ezx6tools
{
    public partial class ExeRedirCfg : Form
    {
        private static bool opened = false;

        private static ExeRedirConfigFormat config = new();

        private static int selected = -1;

        private static ExeRedirCfg? instance = null;

        public ExeRedirCfg()
        {
            InitializeComponent();
            config = ReadConfigs();
        }

        private void ExeRedirCfg_Load(object sender, EventArgs e)
        {
            RenderTargets();
        }

        public static void OpenCfg()
        {
            if (opened)
            {
                instance?.Activate();
                return;
            }
            instance = new();
            instance.Show();
            opened = true;
        }

        private void Select(int index)
        {
            selected = index;
            SelectedLbl.Text = $"Selected target: {selected + 1}";
            RmTargetBtn.Enabled = true;
            TargetBox.Text = config.Targets[selected].Target;
            ExecuteBox.Text = config.Targets[selected].Exe;
            RenderTargets();
        }

        private void Unselect()
        {
            selected = -1;
            SelectedLbl.Text = "No target selected.";
            RmTargetBtn.Enabled = false;
            TargetBox.Text = "";
            ExecuteBox.Text = "";
            RenderTargets();
        }

        private void ExeList_Click(object sender, EventArgs e)
        {
            if (ExeList.SelectedItems.Count == 0) return;
            ListViewItem sel = ExeList.SelectedItems[0];
            Select(int.Parse(sel.Text) - 1);
        }

        private void CreateNewBtn_Click(object sender, EventArgs e)
        {
            config.Targets = config.Targets?.Concat([new ExeRedirConfigFormat.TargetExePair()]).ToArray()!;
            RenderTargets();
            Select(config.Targets.Length - 1);
            Changes();
        }

        private void RenderTargets()
        {
            ExeList.Items.Clear();
            for (int i = 0; i < config.Targets.Length; i++)
            {
                ListViewItem item = new((i + 1).ToString());
                item.SubItems.Add(config.Targets[i].Target);
                item.SubItems.Add(config.Targets[i].Exe);
                ExeList.Items.Add(item);
            }
        }
        public static ExeRedirConfigFormat ReadConfigs()
        {
            try
            {
                string config = File.ReadAllText(Path.Join(Updater.appDataPath, "ezx6tools", "exeredircfg.json"));
                return JsonSerializer.Deserialize<ExeRedirConfigFormat>(config) ?? new ExeRedirConfigFormat();
            }
            catch
            {
                return new ExeRedirConfigFormat();
            }
        }

        private static async Task WriteConfigs()
        {
            string json = JsonSerializer.Serialize(config);
            await File.WriteAllTextAsync(Path.Join(Updater.appDataPath, "ezx6tools", "exeredircfg.json"), json);
            try
            {
                await Program.SendSignal("exeredir-reload");
            }
            catch { }
        }

        private void SetBtn_Click(object sender, EventArgs e)
        {
            if (selected < 0) return;
            config.Targets[selected].Target = TargetBox.Text;
            config.Targets[selected].Exe = ExecuteBox.Text;
            RenderTargets();
            Changes();
        }

        private void ExeRedirCfg_FormClosed(object sender, EventArgs e)
        {
            opened = false;
            instance = null;
        }

        private async void SaveChanges_Click(object sender, EventArgs e)
        {
            SaveChanges.Enabled = false;
            DiscardChanges.Enabled = false;
            await WriteConfigs();
        }

        private void DiscardChanges_Click(object sender, EventArgs e)
        {
            SaveChanges.Enabled = false;
            DiscardChanges.Enabled = false;
            config = ReadConfigs();
            RenderTargets();
            Unselect();
        }

        private void RmTargetBtn_Click(object sender, EventArgs e)
        {
            config.Targets = config.Targets?.Where((_, i) => i != selected).ToArray()!;
            RenderTargets();
            Unselect();
            Changes();
        }

        private void Changes()
        {
            SaveChanges.Enabled = true;
            DiscardChanges.Enabled = true;
        }

        private void ExeRedirCfg_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SaveChanges.Enabled)
            {
                DialogResult result = MessageBox.Show(
                    "You have unsaved changes. Do you want to save them before closing?",
                    "Unsaved Changes",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning
                );
                if (result == DialogResult.Yes)
                {
                    SaveChanges_Click(sender, e);
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }
    }

    public class ExeRedirConfigFormat
    {
        public class TargetExePair
        {
            [JsonPropertyName("target")]
            public string Target { get; set; } = "RobloxPlayerBeta";
            [JsonPropertyName("exe")]
            public string Exe { get; set; } = "";
        }
        [JsonPropertyName("targets")]
        public TargetExePair[] Targets { get; set; } = [];
    }
}
