using System;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;

namespace ItemInfo
{
    [ApiVersion(2, 1)]
    public class ItemInfoPlugin : TerrariaPlugin
    {
        public override string Name => "ItemInfo";
        public override string Author => "AI";
        public override string Description => "Показывает ID предмета, который игрок держит в руках.";
        public override Version Version => new Version(1, 0, 0);

        public ItemInfoPlugin(Main game) : base(game) { }

        public override void Initialize()
        {
            // Регистрируем команду с правом "iteminfo.use" и алиасом "ii"
            Commands.ChatCommands.Add(new Command("iteminfo.use", OnItemInfoCommand, "iteminfo", "ii"));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // Очистка при выгрузке, если понадобится в будущем
            }
            base.Dispose(disposing);
        }

        private void OnItemInfoCommand(CommandArgs args)
        {
            // Проверяем, что команду ввел реальный игрок в игре, а не консоль сервера
            if (!args.Player.RealPlayer)
            {
                args.Player.SendErrorMessage("Эту команду можно использовать только в игре.");
                return;
            }

            // Получаем предмет, который сейчас выделен в инвентаре (в руках)
            Item selectedItem = args.Player.SelectedItem;

            // Проверяем: если предмета нет, его ID = 0 или это "воздух"
            if (selectedItem == null || selectedItem.type == 0 || selectedItem.IsAir)
            {
                args.Player.SendInfoMessage("У вас ничего нет в руках.");
                return;
            }

            // ИСПРАВЛЕНО: используем selectedItem.type вместо selectedItem.netID
            args.Player.SendSuccessMessage($"Вы держите в руках: [c/00ff00:{selectedItem.Name}] (ID: [c/ff8800:{selectedItem.type}])");
        }
    }
}