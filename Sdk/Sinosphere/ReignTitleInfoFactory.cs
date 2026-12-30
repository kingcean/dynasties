using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Trivial.Collection;
using Trivial.Reflection;

namespace Violty.Globalization;

/// <summary>
/// Provides historical information for dynasties and states.
/// </summary>
public static partial class Dynasties
{
    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternHanReignTitles key) => WesternHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="XinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this XinReignTitles key) => Xin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="XuanhanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this XuanhanReignTitles key) => Xuanhan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="EasternHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EasternHanReignTitles key) => EasternHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="CaoWeiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this CaoWeiReignTitles key) => CaoWei.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="ShuHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this ShuHanReignTitles key) => ShuHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="EasternWuReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EasternWuReignTitles key) => EasternWu.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternJinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternJinReignTitles key) => WesternJin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="EasternJinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EasternJinReignTitles key) => EasternJin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerLiangReignTitles key) => FormerLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterLiangReignTitles key) => LaterLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernLiangReignTitles key) => SouthernLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternLiangReignTitles key) => WesternLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernLiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernLiangReignTitles key) => NorthernLiang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerYanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerYanReignTitles key) => FormerYan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterYanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterYanReignTitles key) => LaterYan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernYanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernYanReignTitles key) => SouthernYan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernYanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernYanReignTitles key) => NorthernYan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerQinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerQinReignTitles key) => FormerQin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterQinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterQinReignTitles key) => LaterQin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternQinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternQinReignTitles key) => WesternQin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerZhaoReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerZhaoReignTitles key) => FormerZhao.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterZhaoReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterZhaoReignTitles key) => LaterZhao.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="ChengHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this ChengHanReignTitles key) => ChengHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="XiaOfSixteenKingdomsReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this XiaOfSixteenKingdomsReignTitles key) => XiaOfSixteenKingdoms.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LiuSongReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LiuSongReignTitles key) => LiuSong.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernQiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernQiReignTitles key) => SouthernQi.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LiangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LiangReignTitles key) => Liang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="ChenReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this ChenReignTitles key) => Chen.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernWeiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernWeiReignTitles key) => NorthernWei.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="EasternWeiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EasternWeiReignTitles key) => EasternWei.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternWeiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternWeiReignTitles key) => WesternWei.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernQiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernQiReignTitles key) => NorthernQi.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernZhouReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernZhouReignTitles key) => NorthernZhou.GetReignTitle(key);

    /// <summary>
    /// Gets the Early Lý reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EarlyLyReignTitles key) => EarlyLy.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SuiReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SuiReignTitles key) => Sui.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="TangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this TangReignTitles key) => Tang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WuZhouReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WuZhouReignTitles key) => WuZhou.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterLiangOfFiveDynastiesReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterLiangOfFiveDynastiesReignTitles key) => LaterLiangOfFiveDynasties.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterTangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterTangReignTitles key) => LaterTang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterJinOfFiveDynastiesReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterJinOfFiveDynastiesReignTitles key) => LaterJinOfFiveDynasties.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterHanReignTitles key) => LaterHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterZhouReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterZhouReignTitles key) => LaterZhou.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WuOfTenKingdomsReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WuOfTenKingdomsReignTitles key) => WuOfTenKingdoms.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernTangReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernTangReignTitles key) => SouthernTang.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="FormerShuReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this FormerShuReignTitles key) => FormerShu.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterShuReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterShuReignTitles key) => LaterShu.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WuyueReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WuyueReignTitles key) => Wuyue.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="MinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this MinReignTitles key) => Min.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernChuReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernChuReignTitles key) => SouthernChu.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernHanReignTitles key) => SouthernHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="JingnanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this JingnanReignTitles key) => Jingnan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernHanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernHanReignTitles key) => NorthernHan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernSongReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernSongReignTitles key) => NorthernSong.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="SouthernSongReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this SouthernSongReignTitles key) => SouthernSong.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LiaoReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LiaoReignTitles key) => Liao.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternLiaoReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternLiaoReignTitles key) => WesternLiao.GetReignTitle(key);

    /// <summary>
    /// Gets the Đinh reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this DinhReignTitles key) => Dinh.GetReignTitle(key);

    /// <summary>
    /// Gets the Early Lê reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this EarlyLeReignTitles key) => EarlyLe.GetReignTitle(key);

    /// <summary>
    /// Gets the Lý reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LyReignTitles key) => Ly.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="WesternXiaReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this WesternXiaReignTitles key) => WesternXia.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="JinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this JinReignTitles key) => Jin.GetReignTitle(key);

    /// <summary>
    /// Gets the Trần reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this TranReignTitles key) => Tran.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="YuanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this YuanReignTitles key) => Yuan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="NorthernYuanReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NorthernYuanReignTitles key) => NorthernYuan.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="MingReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this MingReignTitles key)
        => Ming.GetReignTitle(key);

    /// <summary>
    /// Gets the Hồ reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this HoReignTitles key) => Ho.GetReignTitle(key);

    /// <summary>
    /// Gets the Later Trần reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterTranReignTitles key) => LaterTran.GetReignTitle(key);

    /// <summary>
    /// Gets the initial Later Lê reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this PrimitiveLeReignTitles key) => PrimitiveLe.GetReignTitle(key);

    /// <summary>
    /// Gets the Mạc reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this MacReignTitles key) => Mac.GetReignTitle(key);

    /// <summary>
    /// Gets the restored Later Lê reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this RestoredLeReignTitles key) => RestoredLe.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="LaterJinReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this LaterJinReignTitles key) => LaterJin.GetReignTitle(key);

    /// <summary>
    /// Gets the reign-title information for the specified <see cref="QingReignTitles"/> value.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this QingReignTitles key)
        => Qing.GetReignTitle(key);

    /// <summary>
    /// Gets the Tây Sơn reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this TaySonReignTitles key) => TaySon.GetReignTitle(key);

    /// <summary>
    /// Gets the Nguyễn reign-title information.
    /// </summary>
    /// <param name="key">The reign title to look up.</param>
    /// <returns>The requested reign-title information.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The reign title is not supported.</exception>
    public static ReignTitleInfo GetReignTitle(this NguyenReignTitles key) => Nguyen.GetReignTitle(key);
}
