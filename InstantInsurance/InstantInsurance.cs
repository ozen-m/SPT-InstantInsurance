/*
    Instant Insurance - Keep your insured items equipped after death!!
    Copyright (C) 2026  ozen-m

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/

using InstantInsurance.Utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Spt.Config;

// ReSharper disable ParameterOnlyUsedForPreconditionCheck.Local

namespace InstantInsurance;

[Injectable(TypePriority = OnLoadOrder.Preload + 1000)]
public class InstantInsurance(
    InstantInsuranceLogger L,
    ItemHelper itemHelper,
    IEnumerable<IRuntimePatch> patches,
    LostOnDeathConfig lostOnDeathConfig
) : IOnLoad
{
    public const string IncompatibleMessage =
        "This mod is incompatible with SPT's `LostOnDeath.WipeOnRaidStart` configuration. Disable `WipeOnRaidStart`, or use DrakiaXYZ's NoCheese mod together with Instant Insurance instead.";

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (lostOnDeathConfig.WipeOnRaidStart)
        {
            L.Error(IncompatibleMessage);
            throw new InvalidOperationException($"[{nameof(InstantInsurance)}] {IncompatibleMessage}");
        }

        CommonExtensions.SetItemHelper(itemHelper);

        foreach (var patch in patches)
        {
            patch.Enable();
        }

        L.Success("loaded successfully!");
        return Task.CompletedTask;
    }
}
