// Port of d3-transition/src/index.js
namespace D3Net;

// JS (export map):
//   import "./selection/index.js";                                  → partial class Selection: Interrupt, Transition
//   export {default as transition} from "./transition/index.js";   → D3.Transition(name | transition) (Transition/Index.cs)
//   export {default as active} from "./active.js";                  → D3.Active(node, name) (Active.cs)
//   export {default as interrupt} from "./interrupt.js";            → D3.Interrupt(node, name) (Interrupt.cs)
// The class Transition (Transition/Index.cs) carries the transition methods; transition.transition() is the extension
// method TransitionExtensions.Transition (Transition/Transition.cs).
