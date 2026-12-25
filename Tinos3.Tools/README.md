# Tinos3.Tools

`Tinos3.Tools` installs the `tinos3` command line tool. It can clone the [upstream Tinos3 project](https://github.com/tin-systems-platform/tinos3), build it with Cosmos Gen3, and launch it in QEMU with convenient networking and audio options.

## Install

Install the .NET 10 SDK and the [Cosmos Gen3 tools](https://github.com/CosmosOS/Cosmos), then install the tool:

```sh
dotnet tool install --global Tinos3.Tools
```

## Bootstrap an OS checkout

```sh
tinos3 bootstrap
cd Tinos3
```

Pass a directory to choose another destination:

```sh
tinos3 bootstrap ./my-tinos3
```

Bootstrap uses `git clone` and requires Git and network access. The destination must be absent or empty.

## Build

From the repository root or its `Tinos3` kernel directory:

```sh
tinos3 build
```

Choose a checkout explicitly with `--project`:

```sh
tinos3 build --project ./my-tinos3
```

Extra Cosmos build arguments can be passed after `--`:

```sh
tinos3 build -- --help
```

## Run

```sh
tinos3 run --audio --forward 8080:80 --forward 2323:23
```

`--forward HOST:GUEST` forwards host TCP port `HOST` to guest TCP port `GUEST`. Repeat it for each port. `--audio` attaches the Intel HDA sound device. Both use the corresponding `cosmos run` options.

Set a checkout explicitly or pass additional Cosmos run options:

```sh
tinos3 run --project ./my-tinos3 -- --headless
tinos3 run -- --memory 1024
```

Run `tinos3 --help`, `tinos3 build --help`, `tinos3 run --help`, or `tinos3 bootstrap --help` for command summaries.

## License

MIT. See [LICENSE.txt](LICENSE.txt).
