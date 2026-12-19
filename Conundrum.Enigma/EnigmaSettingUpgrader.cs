using Conundrum.Enigma.Catalog;
using Conundrum.Model;

namespace Conundrum.Enigma
{
    /// <summary>
    /// Brings settings written in older shapes up to the current one.
    /// </summary>
    /// <remarks>
    /// A legacy setting has no <see cref="EnigmaMachineSetting.Model"/> and stores its rotors right to left
    /// (fast rotor first). Upgrading makes it a <see cref="EnigmaModels.Custom"/> machine with the rotors left to
    /// right. The wirings, turnover letters, positions and plugboard are kept as they are. The ciphertext can
    /// still differ from what the old engine produced, because the engine now double-steps, applies ring
    /// settings and turns over when a rotor <i>leaves</i> its turnover letter.
    /// </remarks>
    public static class EnigmaSettingUpgrader
    {
        /// <summary>
        /// Whether a setting is in the legacy shape (no model, rotors right to left).
        /// </summary>
        public static bool IsLegacy(EnigmaMachineSetting setting) => string.IsNullOrEmpty(setting.Model);

        /// <summary>
        /// Returns the setting in the current shape.
        /// </summary>
        /// <param name="setting">The setting to upgrade. It is not changed.</param>
        /// <returns>The same instance when it is already current; otherwise an upgraded copy.</returns>
        public static EnigmaMachineSetting Upgrade(EnigmaMachineSetting setting)
        {
            ArgumentNullException.ThrowIfNull(setting);
            if (!IsLegacy(setting))
            {
                return setting;
            }

            var rotors = (setting.Rotors ?? new List<RotorSetting>())
                .Select(r => r == null ? null! : new RotorSetting
                {
                    Name = r.Name,
                    StartingPosition = r.StartingPosition,
                    Position = r.Position,
                    RingSetting = r.RingSetting,
                    Map = r.Map,
                    Notches = r.Notches,
                })
                .Reverse()
                .ToList();

            return new EnigmaMachineSetting
            {
                Id = setting.Id,
                Date = setting.Date,
                Type = setting.Type,
                Name = setting.Name,
                Summary = setting.Summary,
                OwnerUserId = setting.OwnerUserId,
                Revision = setting.Revision,
                Model = EnigmaModels.Custom,
                Rotors = rotors,
                Reflector = setting.Reflector,
                Plugboard = setting.Plugboard,
                Uhr = setting.Uhr,
                BypassCharacters = setting.BypassCharacters,
            };
        }
    }
}
