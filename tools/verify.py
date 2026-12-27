"""Run the same offline verification locally and on GitHub Actions."""
from pathlib import Path
import re
import subprocess
import sys
import tempfile

import bundle

ROOT = bundle.ROOT


def run(*args, **kwargs):
    print("+", *args, flush=True)
    return subprocess.run(args, cwd=ROOT, check=True, **kwargs)


def with_solution(source, code):
    start, finish = "/* Solution Area Start */", "/* Solution Area Finish */"
    if source.count(start) != 1 or source.count(finish) != 1:
        raise RuntimeError("Solution markers changed")
    return source.split(start)[0] + code + source.split(finish)[1]


def check_examples():
    guide = (ROOT / "docs/guide.ja.md").read_text(encoding="utf-8")
    snippets = re.findall(r"^```csharp\n(.*?)^```$", guide, flags=re.MULTILINE | re.DOTALL)
    if not snippets:
        raise RuntimeError("No C# examples found")
    code = ""
    expected = ""
    for snippet in snippets:
        code += "{\n" + snippet + "}\n"
        # Each output line in the guide ends with a comment giving its expected value.
        for line in snippet.splitlines():
            if line.lstrip().startswith("fwr."):
                if "// " not in line:
                    raise RuntimeError(f"Missing expected output in {line}")
                expected += line.rsplit("// ", 1)[1].strip() + "\n"

    with tempfile.TemporaryDirectory() as directory:
        out = Path(directory)
        source = (ROOT / "Program.cs").read_text(encoding="utf-8")
        example = out / "Examples.cs"
        example.write_text(with_solution(source, code), encoding="utf-8")
        run("dotnet", "build", "Submission.csproj", "-c", "Release", "-warnaserror",
            f"-p:Submission={example}", "-o", out / "build")
        result = run("dotnet", out / "build/Submission.dll", input=b"", stdout=subprocess.PIPE)
        if result.stdout != expected.encode("utf-8"):
            raise RuntimeError(f"Guide examples returned {result.stdout!r}, expected {expected!r}")
        print(f"PASS {len(snippets)} examples from docs/guide.ja.md")


def check_profiles():
    # Keep compiler outputs separate. MSBuild can otherwise reuse an assembly built
    # with a different overflow policy or a different set of sources.
    with tempfile.TemporaryDirectory() as directory:
        for mode, strict in [("normal", "false"), ("invariant-checked", "true")]:
            for source, single in [("library", "false"), ("bundle", "true")]:
                artifacts = Path(directory) / f"{mode}-{source}"
                run("dotnet", "run", "--project", "tests", "-c", "Release",
                    "--artifacts-path", artifacts, f"-p:Bundle={single}",
                    f"-p:CheckForOverflowUnderflow={strict}", f"-p:InvariantGlobalization={strict}",
                    "--", mode)


def check_groups(modules):
    groups = {
        "Graph": ["Bfs", "ZeroOneBfs", "Dijkstra", "TopologicalSort", "StronglyConnectedComponents"],
        "SequenceAlgorithms": ["LisIndices", "Inversions", "SlidingMin", "NextPermutation"],
    }
    for group, members in groups.items():
        full = bundle.render(modules, [group])
        if full != bundle.render(modules, members):
            raise RuntimeError(f"{group} does not match the individual selections")
        for name in members:
            chosen = bundle.resolve(modules, [name])
            if set(chosen).intersection(members) != {name}:
                raise RuntimeError(f"{name} pulled in a sibling algorithm")
    small = bundle.resolve(modules, ["Bfs", "LisIndices"])
    if set(small).intersection({"Deque", "FenwickTree", "CoordinateCompression"}):
        raise RuntimeError("Unexpected dependencies in the BFS/LIS selection")


def check_selection():
    modules = bundle.catalog()
    check_groups(modules)
    minimal = bundle.render(modules, []).decode()
    if "class SegmentTree" in minimal or "class FastScanner" not in minimal:
        raise RuntimeError("Unexpected contents of I/O-only template")
    for invalid, name in [({}, "Missing"), ({"A": (["B"], ""), "B": (["A"], "")}, "A")]:
        try:
            bundle.resolve(invalid, [name])
        except ValueError:
            continue
        raise RuntimeError("Invalid dependency graph accepted")

    if bundle.HEADER.encode() != (ROOT / "Program.cs").read_bytes().splitlines()[0]:
        raise RuntimeError("The full template must start with the repository URL")

    # Compile every single selection in its own namespace, without any project references.
    # The example gets a namespace too, so its types cannot mask missing dependencies.
    with tempfile.TemporaryDirectory() as directory:
        out = Path(directory)
        project = out / "Smoke.csproj"
        project.write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <LangVersion>13.0</LangVersion>
    <ImplicitUsings>disable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <StartupObject>Example.Program</StartupObject>
  </PropertyGroup>
</Project>
""", encoding="utf-8")
        for i, name in enumerate(modules):
            data = bundle.render(modules, [name]).decode()
            (out / f"Selection{i}.cs").write_text(f"namespace Selection{i};\n" + data, encoding="utf-8")

        program = out / "Program.cs"
        run(sys.executable, "tools/bundle.py", "UnionFind", "SegmentTree", "SegmentTree",
            "Bfs", "LisIndices", "-o", program)
        source = program.read_text(encoding="utf-8")
        duplicate = subprocess.run(
            [sys.executable, "tools/bundle.py", "-o", program], cwd=ROOT, stderr=subprocess.PIPE
        )
        if duplicate.returncode == 0 or source != program.read_text(encoding="utf-8"):
            raise RuntimeError("Overwrote an existing solution")
        if not source.startswith("// Template: https://github.com/oz-coden/AtCoder-Templates\n"):
            raise RuntimeError("Missing source reference")
        if " Dijkstra(" in source or " Inversions<" in source or source.count("class SegmentTree<") != 1:
            raise RuntimeError("Module selection or deduplication failed")
        example = """
        int n = fsc.NextInt(), q = fsc.NextInt();
        var graph = new Graph(n);
        graph.AddDirected(0, 1);
        graph.AddDirected(1, 2);
        fwr.WriteLine(SequenceAlgorithms.LisIndices(graph.Bfs(0)).Length);
        var sets = new UnionFind(n);
        var sums = new SegmentTree<long>(fsc.NextLongArray(n), 0, (x, y) => x + y);
        while (q-- > 0)
        {
            int op = fsc.NextInt(), a = fsc.NextInt(), b = fsc.NextInt();
            if (op == 0) sets.Merge(a, b);
            if (op == 1) fwr.WriteLineYesNo(sets.Same(a, b));
            if (op == 2) sums[a] += b;
            if (op == 3) fwr.WriteLine(sums.Prod(a, b));
        }
        """
        source = with_solution(source, example)
        program.write_text("namespace Example;\n" + source, encoding="utf-8")
        run("dotnet", "build", project, "-c", "Release")
        data = b"4 6\n1 2 3 4\n1 1 3\n0 1 3\n1 3 1\n3 1 4\n2 2 -5\n3 0 3\n"
        result = run("dotnet", out / "bin/Release/net9.0/Smoke.dll", input=data, stdout=subprocess.PIPE)
        if result.stdout != b"3\nNo\nYes\n9\n1\n":
            raise RuntimeError(f"Unexpected stdout: {result.stdout!r}")
        print(f"PASS {len(modules)} standalone module builds and the stdin/stdout example")


if __name__ == "__main__":
    run(sys.executable, "tools/bundle.py", "--check")
    run("dotnet", "build", "Submission.csproj", "-c", "Release", "-warnaserror", "-p:Submission=Program.cs")
    check_profiles()
    check_selection()
    check_examples()
