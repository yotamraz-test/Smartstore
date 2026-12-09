---
description: License compatibility between SmartStoreNET and Smartstore for code copied during the port
---

# License compatibility

Porting code and tests from SmartStoreNET into Smartstore is only allowed if the licenses are compatible. This page records the result of reading the license files of both repositories.

## Findings

| Repository | File | License text | README statement |
| --- | --- | --- | --- |
| SmartStoreNET | `LICENSE.txt` (and `src/Presentation/SmartStore.Web/license.txt`) | GNU General Public License, version 3 (29 June 2007) | "released under the GPLv3 license" |
| Smartstore | `LICENSE` | GNU Affero General Public License, version 3 (19 November 2007) | "released under the AGPL license" |

`SmartStoreNET/CREDITS.txt` names the copyright holder as SmartStore AG (1999-2018); both repositories are published by the same project (`smartstoreag`).

Note: the milestone brief assumed that Smartstore is GPLv3. The license file in the Smartstore repository is the AGPLv3 text, not the GPLv3 text. The conclusion below accounts for that.

## Conclusion

* GPLv3 code may be combined with AGPLv3 code. Section 13 of GPLv3 and section 13 of AGPLv3 explicitly permit linking or combining works under the two licenses; the AGPLv3-covered part stays under AGPLv3 (its network-use clause applies to the combination), while the GPLv3 part remains under GPLv3 and is not relicensed by being copied.
* Copying SmartStoreNET sources and tests into Smartstore is therefore allowed. Copied files must keep their original copyright notices and the project license must remain AGPLv3.
* The direction is one-way: Smartstore code must not be copied back into SmartStoreNET without relicensing considerations (AGPLv3 to GPLv3 is not permitted).
* Third-party code in either repository keeps its own license (see the `CREDITS.txt` file and the `lib/` folder of SmartStoreNET). Do not copy anything from `SmartStoreNET/lib` or third-party content without checking its license first.
* `Dnn.Platform` and `mojoportal` are unrelated projects with their own licenses and must not be copied from.

## Checklist before copying

1. The source file belongs to SmartStoreNET (not `lib/` or vendored third-party content).
2. Keep copyright headers if present.
3. Record the origin in the commit message when porting a larger unit.
