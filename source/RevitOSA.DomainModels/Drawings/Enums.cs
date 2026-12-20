namespace RevitOSA.DomainModels.Drawings;

/// <summary>
///     Функциональный тип вида (для идентификации назначения вида по имени).
///     Лист: зависит только от .NET.
/// </summary>
public enum ViewFunctionalType
{
    /// <summary>
    ///     Общий вид (план/разрез без уточнения).
    /// </summary>
    GeneralArrangement,

    /// <summary>
    ///     Общий вид — разрез.
    /// </summary>
    GeneralArrangementSection,

    /// <summary>
    ///     Общий вид — фрагмент.
    /// </summary>
    GeneralArrangementDetail,

    /// <summary>
    ///     Опалубочный чертёж.
    /// </summary>
    Formwork,

    /// <summary>
    ///     Опалубочный чертёж — разрез.
    /// </summary>
    FormworkSection,

    /// <summary>
    ///     Опалубочный чертёж — фрагмент.
    /// </summary>
    FormworkDetail,

    /// <summary>
    ///     Армирование.
    /// </summary>
    Reinforcement,

    /// <summary>
    ///     Армирование — дополнительное.
    /// </summary>
    ReinforcementAdditional,

    /// <summary>
    ///     Армирование — разрез.
    /// </summary>
    ReinforcementSection,

    /// <summary>
    ///     Армирование — фрагмент.
    /// </summary>
    ReinforcementDetail,

    /// <summary>
    ///     Общий разрез.
    /// </summary>
    GeneralSection,

    /// <summary>
    ///     Разрез.
    /// </summary>
    Section,

    /// <summary>
    ///     Фрагмент.
    /// </summary>
    Detail,

    /// <summary>
    ///     Фрагмент (общий термин).
    /// </summary>
    Fragment,

    /// <summary>
    ///     Неизвестный тип.
    /// </summary>
    Unknow
}
