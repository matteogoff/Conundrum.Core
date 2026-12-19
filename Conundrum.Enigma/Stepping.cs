using System.Diagnostics;

namespace Conundrum.Enigma
{
    /// <summary>
    /// The stepping mechanisms used by the Enigma models.
    /// </summary>
    public enum StepperKind
    {
        /// <summary>Pawls and ratchets, with the middle-rotor double step (I, M3, M4, D, K, Railway, T).</summary>
        Lever,

        /// <summary>Cog wheels that turn like an odometer and also drive the reflector (Zählwerk G).</summary>
        CogWheel,
    }

    /// <summary>
    /// What moved on one key press.
    /// </summary>
    /// <param name="SteppedRotors">Indices (left to right) of the rotors that moved.</param>
    /// <param name="ReflectorStepped">Whether the reflector moved.</param>
    /// <param name="DoubleStep">Whether a rotor stepped because of its own notch (the lever double step).</param>
    public sealed record StepResult(IReadOnlyList<int> SteppedRotors, bool ReflectorStepped, bool DoubleStep);

    /// <summary>
    /// A rule for which wheels move when a key is pressed. Stepping happens before the signal passes.
    /// </summary>
    public interface IStepper
    {
        /// <summary>The mechanism this stepper implements.</summary>
        StepperKind Kind { get; }

        /// <summary>
        /// Moves the wheels for one key press.
        /// </summary>
        /// <param name="rotors">The rotors, left to right. Rotors whose <see cref="Rotor.Steps"/> is false are ignored.</param>
        /// <param name="reflector">The reflector, which moves only if it is driven and the mechanism drives it.</param>
        /// <returns>What moved.</returns>
        StepResult Advance(IReadOnlyList<Rotor> rotors, IReflector reflector);
    }

    /// <summary>
    /// Finds the stepper for a <see cref="StepperKind"/>.
    /// </summary>
    public static class Steppers
    {
        /// <summary>The lever (ratchet) mechanism.</summary>
        public static readonly IStepper Lever = new LeverStepper();

        /// <summary>The cog-wheel (Zählwerk) mechanism.</summary>
        public static readonly IStepper CogWheel = new CogWheelStepper();

        /// <summary>Returns the stepper for a kind.</summary>
        public static IStepper For(StepperKind kind) => kind switch
        {
            StepperKind.Lever => Lever,
            StepperKind.CogWheel => CogWheel,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown stepper kind."),
        };

        /// <summary>The indices of the stepping rotors, from the right-most (fast) rotor leftwards.</summary>
        internal static List<int> SteppingRightToLeft(IReadOnlyList<Rotor> rotors)
        {
            var result = new List<int>();
            for (int i = rotors.Count - 1; i >= 0; i--)
            {
                if (rotors[i].Steps)
                {
                    result.Add(i);
                }
            }
            return result;
        }
    }

    /// <summary>
    /// The lever mechanism. One pawl per stepping rotor pushes on every key press:
    /// the right-most pawl always moves the fast rotor; each other pawl drops into the notch of the rotor to its
    /// right when that rotor is at its turnover, and then moves <i>both</i> rotors. That is why the middle rotor
    /// moves twice in a row (the double step): ADU → ADV → AEW → BFX.
    /// </summary>
    public sealed class LeverStepper : IStepper
    {
        /// <inheritdoc />
        public StepperKind Kind => StepperKind.Lever;

        /// <inheritdoc />
        public StepResult Advance(IReadOnlyList<Rotor> rotors, IReflector reflector)
        {
            var order = Steppers.SteppingRightToLeft(rotors);
            if (order.Count == 0)
            {
                return new StepResult(Array.Empty<int>(), false, false);
            }

            // Read every notch before anything moves: the pawls act together.
            var atTurnover = order.Select(i => rotors[i].AtTurnover).ToArray();
            var moves = new bool[rotors.Count];
            bool doubleStep = false;
            moves[order[0]] = true;
            for (int j = 1; j < order.Count; j++)
            {
                if (atTurnover[j - 1])
                {
                    moves[order[j]] = true;
                    if (j - 1 >= 1)
                    {
                        // The pawl also pushes the notched rotor itself; the fast rotor moves anyway.
                        moves[order[j - 1]] = true;
                        doubleStep = true;
                    }
                }
            }

            var stepped = new List<int>();
            for (int i = 0; i < rotors.Count; i++)
            {
                if (moves[i])
                {
                    rotors[i].Step();
                    stepped.Add(i);
                }
            }
            if (doubleStep)
            {
                Debug.WriteLine("Lever stepper: double step");
            }
            return new StepResult(stepped, false, doubleStep);
        }
    }

    /// <summary>
    /// The cog-wheel mechanism of the Zählwerk Enigma (A28, G31): an odometer with no double step. Each rotor
    /// moves the next one on only when it leaves a turnover, and the left rotor drives the reflector.
    /// </summary>
    public sealed class CogWheelStepper : IStepper
    {
        /// <inheritdoc />
        public StepperKind Kind => StepperKind.CogWheel;

        /// <inheritdoc />
        public StepResult Advance(IReadOnlyList<Rotor> rotors, IReflector reflector)
        {
            var order = Steppers.SteppingRightToLeft(rotors);
            var stepped = new List<int>();
            bool reflectorStepped = false;
            for (int j = 0; j < order.Count; j++)
            {
                var rotor = rotors[order[j]];
                bool carry = rotor.AtTurnover;
                rotor.Step();
                stepped.Add(order[j]);
                if (!carry)
                {
                    break;
                }
                if (j == order.Count - 1 && reflector.IsDriven)
                {
                    reflector.Step();
                    reflectorStepped = true;
                }
            }
            stepped.Sort();
            return new StepResult(stepped, reflectorStepped, false);
        }
    }
}
