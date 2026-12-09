using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace ezx6tools
{
    public partial class ExeRedirCfg : Form
    {
        private static bool opened = false;

        private static readonly ExeRedirConfigFormat config = ExeRedirCfg.ReadConfigs();

        private static int selected = -1;

        public ExeRedirCfg()
        {
            InitializeComponent();
        }

        private void ExeRedirCfg_Load(object sender, EventArgs e)
        {

        }

        public static void OpenCfg()
        {
            if (opened) return;
            ExeRedirCfg exeRedirCfg = new();
            exeRedirCfg.Show();
            opened = true;
        }

        private void ExeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ExeList.SelectedItems.Count == 0) return;
            ListViewItem sel = ExeList.SelectedItems[0];
            selected = int.Parse(sel.Text);
            SelectedLbl.Text = $"Selected executable: {selected}";
            RmTargetBtn.Enabled = true;
            TargetBox.Text = config.Targets[selected].Target;
            ExecuteBox.Text = config.Targets[selected].Exe;
            RenderTargets();
        }

        private void CreateNewBtn_Click(object sender, EventArgs e)
        {
            config.Targets = config.Targets?.Concat([new ExeRedirConfigFormat.TargetExePair()]).ToArray()!;
            ListViewItem sel = ExeList.Items[^1];
            sel.Selected = true;
            ExeList_SelectedIndexChanged(sender, e);
        }

        private void RenderTargets()
        {
            ExeList.Items.Clear();
            if (config.Targets == null) return;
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

        private void SetBtn_Click(object sender, EventArgs e)
        {
            if (selected < 0) return;
            config.Targets[selected].Target = TargetBox.Text;
            config.Targets[selected].Exe = ExecuteBox.Text;
        }
    }

    public class ExeRedirConfigFormat
    {
        public class TargetExePair
        {
            public string Target { get; set; } = "RobloxPlayerBeta";
            public string Exe { get; set; } = "";
        }
        public TargetExePair[] Targets { get; set; } = [];
    }
}
