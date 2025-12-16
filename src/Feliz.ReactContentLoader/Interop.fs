namespace Feliz.ReactContentLoader

open Fable.Core
open Fable.Core.JsInterop

[<Erase; RequireQualifiedAccess>]
module Interop =
    let inline mkStyleProp (key: string) (value: obj) : IStyleProp = unbox (key, value)
    let inline mkReactContentLoaderProp (key: string) (value: obj) : IReactContentLoaderProp = unbox (key, value)
    let ReactContentLoader : Feliz.ReactElement = importDefault "react-content-loader"
    let Facebook : Feliz.ReactElement = import "Facebook" "react-content-loader"
    let Instagram : Feliz.ReactElement = import "Instagram" "react-content-loader"
    let Code : Feliz.ReactElement = import "Code" "react-content-loader"
    let List : Feliz.ReactElement = import "List" "react-content-loader"
    let BulletList : Feliz.ReactElement = import "BulletList" "react-content-loader"