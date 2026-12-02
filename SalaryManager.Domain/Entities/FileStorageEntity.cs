namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 添付ファイル
/// </summary>
/// <param name="id">ID</param>
/// <param name="title">タイトル</param>
/// <param name="fileName">ファイル名</param>
/// <param name="image">画像</param>
/// <param name="remarks">備考</param>
/// <param name="createDate">作成日</param>
/// <param name="updateDate">更新日</param>
[Table("FileStorage")]
[JPTable("添付ファイル")]
public sealed record class FileStorageEntity(
    int id,
    string title,
    string fileName,
    byte[] image,
    string remarks,
    DateOnly createDate,
    DateOnly updateDate) : ITableEntity
{
    /// <summary> ID </summary>
    [Column("ID")]
    [JPColumn("ID", false)]
    public int ID => id;

    /// <summary> タイトル </summary>
    [Column("Title")]
    [JPColumn("タイトル", true)]
    public string Title => title;

    /// <summary> ファイル名 </summary>
    [Column("FileName")]
    [JPColumn("ファイル名", true)]
    public string FileName => fileName;

    /// <summary> 画像 </summary>
    [Column("Image")]
    [JPColumn("画像", true)]
    public byte[] Image => image;

    /// <summary> 備考 </summary>
    [Column("Remarks")]
    [JPColumn("備考", true)]
    public string Remarks => remarks;

    /// <summary> 作成日 </summary>
    [Column("CreateDate")]
    [JPColumn("作成日", false)]
    public DateOnly CreateDate => createDate;

    /// <summary> 作成日 </summary>
    [Column("UpdateDate")]
    [JPColumn("更新日", false)]
    public DateOnly UpdateDate => updateDate;
}
