namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 添付ファイル
/// </summary>
[TableName("FileStorage", "添付ファイル")]
public sealed record class FileStorageEntity : ColumnBase, IEntity
{
    public FileStorageEntity(
        int id,
        string title,
        string fileName,
        byte[] image,
        string remarks,
        DateOnly createDate,
        DateOnly updateDate)
    {
        base.ID = id;
        this.Title = title;
        this.FileName = fileName;
        this.Image = image;
        this.Remarks = remarks;
        this.CreateDate = createDate;
        this.UpdateDate = updateDate;
    }

    /// <summary> タイトル </summary>
    [ColumnName("Title", "タイトル")]
    public string Title { get; }

    /// <summary> ファイル名 </summary>
    [ColumnName("FileName", "ファイル名")]
    public string FileName { get; }

    /// <summary> 画像 </summary>
    [ColumnName("Image", "画像")]
    public byte[] Image { get; }

    /// <summary> 備考 </summary>
    [ColumnName("Remarks", "備考")]
    public string Remarks { get; }

    /// <summary> 作成日 </summary>
    [ColumnName("CreateDate", "作成日")]
    public DateOnly CreateDate { get; }

    /// <summary> 作成日 </summary>
    [ColumnName("UpdateDate", "更新日")]
    public DateOnly UpdateDate { get; }
}
