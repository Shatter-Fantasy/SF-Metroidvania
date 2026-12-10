using UnityEngine.UIElements;

namespace SFEditor.Characters.Data
{
    using SFEditor.Data;
    using SF.Characters;

    [UxmlElement]
    public partial class CharacterListView : DataListView<CharacterDatabase, CharacterDTO>
    {
        protected override string _dataFilePath => "Assets/Data/Character/";

        public CharacterListView() { }
        public CharacterListView(CharacterDatabase characterDatabase) : base(characterDatabase) { }
    }
}