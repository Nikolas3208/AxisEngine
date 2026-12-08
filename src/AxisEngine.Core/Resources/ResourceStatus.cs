namespace AxisEngine.Core.Resources
{
    public enum ResourceStatus
    {
        /// <summary>Менеджер про ресурс ещё ничего не знает, либо ассет ещё загружается.</summary>
        NotLoaded,

        /// <summary>Ассет готов, ресурс поставлен в очередь создания и ещё не создан.</summary>
        Creating,

        /// <summary>Ресурс создан и зарегистрирован.</summary>
        Ready,

        /// <summary>Ассет не загрузился или ресурс не удалось создать.</summary>
        Failed
    }
}