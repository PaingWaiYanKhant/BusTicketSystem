using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using MaterialSkin;
using System.Collections.Generic;
using MaterialSkin.Controls;

namespace BusTicketSystem.WinFormsApp
{
    public class GenericEditDialog : MaterialForm
    {
        private object _targetObject;
        private string[] _ignoreFields;
        private Dictionary<string, List<DropdownItem>> _lookups;
        private MaterialButton btnSave;
        private MaterialButton btnCancel;
        private FlowLayoutPanel pnlFields;

        public GenericEditDialog(object targetObject, string title = "Edit Record", string[]? ignoreFields = null, Dictionary<string, List<DropdownItem>>? lookups = null)
        {
            _targetObject = targetObject;
            _ignoreFields = ignoreFields ?? Array.Empty<string>();
            _lookups = lookups ?? new Dictionary<string, List<DropdownItem>>();
            this.Text = title;
            InitializeComponent();
            InitializeMaterialSkin();
            GenerateFields();
        }

        private void InitializeMaterialSkin()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Brown500, Primary.Brown700, Primary.Brown100, Accent.DeepOrange200, TextShade.WHITE
            );
        }

        private void InitializeComponent()
        {
            this.ClientSize = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            pnlFields = new FlowLayoutPanel()
            {
                Location = new Point(20, 80),
                Size = new Size(460, 450),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            btnSave = new MaterialButton()
            {
                Text = "SAVE",
                Location = new Point(280, 550),
                AutoSize = true
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new MaterialButton()
            {
                Text = "CANCEL",
                Location = new Point(380, 550),
                Type = MaterialButton.MaterialButtonType.Text,
                AutoSize = true
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.Add(pnlFields);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void GenerateFields()
        {
            PropertyInfo[] properties = _targetObject.GetType().GetProperties();
            foreach (var prop in properties)
            {
                // Skip read-only, collection properties, or ignored fields (like Primary Keys on Add)
                if (!prop.CanWrite || prop.PropertyType.IsGenericType) continue;
                if (Array.Exists(_ignoreFields, f => f.Equals(prop.Name, StringComparison.OrdinalIgnoreCase))) continue;

                if (_lookups.ContainsKey(prop.Name))
                {
                    var cbField = new MaterialComboBox()
                    {
                        Hint = prop.Name,
                        Width = 400,
                        Margin = new Padding(5, 10, 5, 10),
                        Tag = prop
                    };
                    
                    var items = _lookups[prop.Name];
                    foreach (var item in items)
                    {
                        cbField.Items.Add(item);
                    }
                    
                    var currentValue = prop.GetValue(_targetObject);
                    if (currentValue != null)
                    {
                        if (int.TryParse(currentValue.ToString(), out int val))
                        {
                            var selected = items.Find(x => x.Value == val);
                            if (selected != null)
                                cbField.SelectedItem = selected;
                        }
                    }
                    pnlFields.Controls.Add(cbField);
                }
                else
                {
                    var txtField = new MaterialTextBox2()
                    {
                        Hint = prop.Name,
                        Text = prop.GetValue(_targetObject)?.ToString() ?? "",
                        Width = 400,
                        Margin = new Padding(5, 10, 5, 10),
                        Tag = prop
                    };
                    pnlFields.Controls.Add(txtField);
                }
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                foreach (Control ctrl in pnlFields.Controls)
                {
                    if (ctrl is MaterialTextBox2 txt && txt.Tag is PropertyInfo prop)
                    {
                        if (string.IsNullOrEmpty(txt.Text) && Nullable.GetUnderlyingType(prop.PropertyType) != null)
                        {
                            prop.SetValue(_targetObject, null);
                            continue;
                        }

                        var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                        
                        object value;
                        if (targetType == typeof(TimeSpan))
                        {
                            value = TimeSpan.Parse(txt.Text);
                        }
                        else if (targetType == typeof(DateTime))
                        {
                            value = DateTime.Parse(txt.Text);
                        }
                        else
                        {
                            value = Convert.ChangeType(txt.Text, targetType);
                        }
                        prop.SetValue(_targetObject, value);
                    }
                    else if (ctrl is MaterialComboBox cb && cb.Tag is PropertyInfo cbProp)
                    {
                        var targetType = Nullable.GetUnderlyingType(cbProp.PropertyType) ?? cbProp.PropertyType;
                        if (cb.SelectedItem is DropdownItem item)
                        {
                            object value = Convert.ChangeType(item.Value, targetType);
                            cbProp.SetValue(_targetObject, value);
                        }
                    }
                }
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data. Please check your inputs. Details: " + ex.Message);
            }
        }
    }
}
