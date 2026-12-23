namespace GW2EIBuilders;

public class JSONBuilderSettings
{
    public bool TimelineArrays { get; init; } = true;
    
    /// <summary>
    /// Adds the combat replay's mechanic and skill drawings to <see cref="GW2EIJSON.JsonCombatReplayMetaData"/>
    /// </summary>
    public bool CombatReplayDecorations { get; init; } = false;

    public JSONBuilderSettings()
    {

    }
}
