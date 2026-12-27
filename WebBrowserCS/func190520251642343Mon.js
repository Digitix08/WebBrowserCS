// JavaScript source code
// this file needs to be in docroot as else itll copy in the wrong place
// for console
function formatConsoleArgs(args, mode) {
    if (args.length == 0) {
        if (mode == "assert") return "Assertion failed";
        else return "";
    }
    var first = args[0];
    var parts = [];
    var argIndex = 1;
    if (mode == "assert") {
        if (!first) {
            var text = "Assertion failed";
            if (args.length > 1) {
                text += ":";
                first = args[1];
                argIndex++;
            }
            else first = "";
            parts.push(text);
        }
        else return null;
    }

    // Format specifiers only apply when the first argument is a string
    if (typeof first == "string") {
        var formatted = "";
        for (var i = 0; i < first.length; i++) {
            if (first.charAt(i) == "%" && i + 1 < first.length) {
                var spec = first.charAt(i + 1);

                if (spec == "%") {
                    formatted += "%";
                    i++;
                    continue;
                }

                if (argIndex < args.length) {
                    var val = args[argIndex];

                    if (spec == "s" || spec == "o" || spec == "O") {
                        formatted += String(val);
                        argIndex++;
                        i++;
                        continue;
                    } else if (spec == "d" || spec == "i") {
                        formatted += String(parseInt(val, 10));
                        argIndex++;
                        i++;
                        continue;
                    } else if (spec == "f") {
                        formatted += String(parseFloat(val));
                        argIndex++;
                        i++;
                        continue;
                    } else if (spec == "c") {
                        // Consume the CSS argument silently so it doesn't clutter the output
                        argIndex++;
                        i++;
                        console.warn("CSS Formatted strings are not supported!");
                        continue;
                    } else if (spec == "%") {
                        formatted += spec;
                        i++;
                        continue;
                    }
                }
            }
            formatted += first.charAt(i);
        }
        parts.push(formatted);
    } else {
        parts.push(String(first));
    }

    // Append any remaining arguments not consumed by % placeholders
    for (var j = argIndex; j < args.length; j++) {
        parts.push(String(args[j]));
    }

    return parts.join(" ");
}

window.console = {
    log: function () {
        if (arguments.length != 0)
            external.log(formatConsoleArgs(arguments, "log"));
    },
    info: function () {
        if (arguments.length != 0)
            external.info(formatConsoleArgs(arguments, "log"));
    },
    warn: function () {
        if (arguments.length != 0)
            external.warn(formatConsoleArgs(arguments, "log"));
    },
    error: function () {
        if (arguments.length != 0)
            external.error(formatConsoleArgs(arguments, "log"));
    },
    clear: function () {
        external.clear();
    },
    debug: function () {
        if (arguments.length != 0)
            external.debug(formatConsoleArgs(arguments, "log"));
    },
    assert: function () {
        var result = formatConsoleArgs(arguments, "assert");
        if (result !== null) external.error(result);
    }
};
//other stuff