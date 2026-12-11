# shell.nix
# Import pkgs from your system's default <nixpkgs> channel
let
  pkgs = import <nixpkgs> {};
in
  pkgs.mkShell {
    buildInputs = [
      pkgs.nodejs
      pkgs.nodePackages."@angular/cli"
    ];
  }
