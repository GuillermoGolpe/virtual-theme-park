# shell.nix
{ pkgs ? import <nixpkgs> {} }:

let
  # 1. Define a list of the SDKs you want to combine.
  #    Ensure these packages exist in your nixpkgs version.
  #    I'll assume .NET 9 is available as `dotnet-sdk_9` for this example.
  #    (As of late 2025, it should be).
  dotnetSDKs = [
    pkgs.dotnet-sdk_8
    # pkgs.dotnet-sdk_9
  ];

  # 2. Create a new, combined package using the special function.
  #    This is the key to the solution.
  combinedDotnet = pkgs.dotnetCorePackages.combinePackages dotnetSDKs;

in
  # 3. Use the new combined package in your shell.
  pkgs.mkShell {
    buildInputs = [
      combinedDotnet
      # You can still add other tools here
      # pkgs.git
    ];
  }
