using System;

// ReSharper disable InconsistentNaming
namespace RevitOSA.Common.Parameters;

/// <summary>
///     GUID'и общих (project) параметров проекта.
///     Лист: зависит только от Revit API.
/// </summary>
public static class ParameterGuids
{
    // Dims — размеры
    public static readonly Guid p_Dims_Height = new("da753fe3-ecfa-465b-9a2c-02f55d0c2ff1");
    public static readonly Guid p_Dims_Width = new("8f2e4f93-9472-4941-a65d-0ac468fd6a5d");
    public static readonly Guid p_Dims_Length = new("748a2515-4cc9-4b74-9a69-339a8d65a212");
    public static readonly Guid p_Dims_Thickness = new("293f055d-6939-4611-87b7-9a50d0c1f50e");
    public static readonly Guid p_Dims_Diameter = new("9b679ab7-ea2e-49ce-90ab-0549d5aa36ff");
    public static readonly Guid p_Dims_Elevation = new("6ca8be7d-c26e-4287-bef4-a95cbbccfe39");
    public static readonly Guid p_Dims_InRunningMeters = new("844a01e2-19fc-4dc5-baa0-a4bda30ef1f6");

    // Identity — идентификация
    public static readonly Guid p_Identity_Zone = new("c78f0a7d-b68b-4d21-a247-1c8c6ced8bc5");
    public static readonly Guid p_Identity_Section = new("c5cd7b89-b2f0-45c4-98ba-0323ed9b25f9");
    public static readonly Guid p_Identity_Level = new("9eabf56c-a6cd-4b5c-a9d0-e9223e19ea3f");
    public static readonly Guid p_Identity_Name = new("e6e0f5cd-3e26-485b-9342-23882b20eb43");
    public static readonly Guid p_Identity_MainElement = new("7b011a82-6ead-45ee-a188-7a7721dfb452");
    public static readonly Guid p_Identity_Number_OfPile = new("8d2d9fad-1799-4428-8724-3354c4183462");

    // Mark — маркировка
    public static readonly Guid p_Mark_Construction = new("5d369dfb-17a2-4ae2-a1a1-bdfc33ba7405");
    public static readonly Guid p_Mark_Item = new("92ae0425-031b-40a9-8904-023f7389963b");
    public static readonly Guid p_Mark_Void = new("01b0db9a-3ed0-4957-98c2-7bbaf81892cb");
    public static readonly Guid p_Mark_Complicate_Length1 = new("476aa446-b9ab-4f3c-99ea-7d2740b0ed8b");
    public static readonly Guid p_Mark_Complicate_Length2 = new("2b1c2c3f-123d-4b25-8096-86b8bb920ce1");
    public static readonly Guid p_Mark_Complicate_Length3 = new("810c026d-79ed-4f10-b45e-5db312ae43bb");
    public static readonly Guid p_Mark_Complicate_Text1 = new("3601a2b2-2cdc-4e35-bb35-1de1737c45a8");
    public static readonly Guid p_Mark_Complicate_Text2 = new("e6e4bdf9-cec1-4b4d-8a08-89aa2f668931");

    // Reinf — размеры армирования
    public static readonly Guid p_Reinf_A = new("b5ef18b4-453e-49bd-b26c-dfb3bd3ca79c");
    public static readonly Guid p_Reinf_B = new("bef64550-0992-4b59-a616-1acaa2e24065");
    public static readonly Guid p_Reinf_V = new("4d1d1719-6bd9-4357-9378-a1d77871e0fd");
    public static readonly Guid p_Reinf_Class = new("32a47c7f-e91d-4a8e-bf24-927cb679b4d1");
    public static readonly Guid p_Reinf_Prefix = new("dce379c0-5e32-4695-b16a-d76ef0100172");

    // Прочее
    public static readonly Guid p_Mass = new("32989501-0d17-4916-8777-da950841c6d7");
    public static readonly Guid p_Material = new("8b5e61a2-b091-491c-8092-0b01a55d4f44");
    public static readonly Guid p_Amount = new("8d057bb3-6ccd-4655-9165-55526691fe3a");
    public static readonly Guid p_TitleBlock_SheetNumber = new("b6e73342-b6cd-42c5-86c5-64b04b5b88de");
    public static readonly Guid p_TitleBlock_SheetSet = new("7f0c8590-53a2-4ddf-aaed-c70eb9b687bc");
}
// ReSharper restore InconsistentNaming
