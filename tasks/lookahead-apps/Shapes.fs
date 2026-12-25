module A
type Shape = Circle of float | Square of float
let area = function Circle r -> System.Math.PI * r * r | Square a -> a * a
[<EntryPoint>]
let main _ = [ Circle 1.0; Square 2.0 ] |> List.sumBy area |> printfn "%f"; 0
