This plugin showcases a bug in the SharedTypes (Capabilities) system in CounterStrikeSharp (tested on v1.0.356).
The bug is that the API holds old var data after the Core plugin gets reloaded, to test this install the plugin and reproduce the following steps:

1. Use /coretest and /exttest commands. /coretest gives the testTime from the Core plugin while /exttest gives the testTime a separate plugin retrieved from the core via the api. They should be the exact same.
2. Run `css_plugins reload "SharedTypes Test - Core"` (or unload and load the plugin) via server console. Rerun /coretest and /exttest in chat. /coretest will have a higher time than /exttest, indicating a desync between the Api and Core. 
3. Run `css_plugins reload "SharedTypes Test - Plugin"` (or unload and load the plugin) via server console. Rerun /coretest and /exttest in chat. You will notice that the results are still different but haven't changed since that last test.

This is a huge issue as it goes for every single method exposed by the API. Any method of the API will write data to the old vars which are somehow still around, meaning the Core can't get fed any new data by the plugins using its Api. Another test for this is to completely unload the Core plugin, the following will happen.

1. Use /coretest and /exttest commands. /coretest gives the testTime from the Core plugin while /exttest gives the testTime a separate plugin retrieved from the core via the api. They should be the exact same.
2. Run `css_plugins unload "SharedTypes Test - Core"` via server console. Rerun /coretest and /exttest in chat. /coretest will not print anything in chat while /exttest still prints the time in chat, retaining the old var data from before unloading/reloading the Core plugin.
