using System;
using System.Threading.Tasks;

namespace WinForm_CK
{
    // Interface để đồng bộ hóa dữ liệu giữa các form
    public interface IDataRefresh
    {
        Task RefreshStatistics();
        void OnDataChanged();
    }

    // Event args cho việc thay đổi dữ liệu
    public class DataChangedEventArgs : EventArgs
    {
        public string Action { get; set; } // "Add", "Update", "Delete"
        public string EntityType { get; set; } // "UngVien", "ViTri"
        public string EntityId { get; set; }

        public DataChangedEventArgs(string action, string entityType, string entityId = null)
        {
            Action = action;
            EntityType = entityType;
            EntityId = entityId;
        }
    }

    // Delegate cho sự kiện thay đổi dữ liệu
    public delegate void DataChangedEventHandler(object sender, DataChangedEventArgs e);
}